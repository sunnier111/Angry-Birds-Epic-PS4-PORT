import json
from pathlib import Path
from graphify.extract import extract
from graphify.detect import detect
from graphify.paths import out_path
from graphify.watch import _read_build_excludes, _read_build_gitignore
from graphify.cache import save_semantic_cache
from graphify.build import build_from_json
from graphify.cluster import cluster, score_all
from graphify.analyze import god_nodes, surprising_connections, suggest_questions
from graphify.report import generate
from graphify.export import to_json
from graphify.diagnostics import diagnose_extraction, format_diagnostic_report

root = Path.cwd()
out = root / 'graphify-out'
def load(name):
    return json.loads((out / name).read_text(encoding='utf-8'))
def save(name, value):
    (out / name).write_text(json.dumps(value, indent=2, ensure_ascii=False), encoding='utf-8')

chunk = load('.graphify_chunk_01.json')
assert isinstance(chunk['nodes'], list) and isinstance(chunk['edges'], list)
uncached = (out / '.graphify_uncached.txt').read_text().splitlines()
for source in uncached:
    actual = len(Path(source).read_text(encoding='utf-8').splitlines())
    if chunk.get('coverage', {}).get(source, 0) < actual:
        raise ValueError('Incomplete semantic coverage: ' + source)
chunk['usage_available'] = False
save('.graphify_chunk_01.json', chunk)
cached = load('.graphify_cached.json')
save_semantic_cache(chunk['nodes'], chunk['edges'], chunk.get('hyperedges', []),
    root=str(root), allowed_source_files=uncached,
    prompt_file='C:/Users/brun1/.codex/skills/graphify/references/extraction-spec.md')
semantic = {key: cached.get(key, []) + chunk.get(key, []) for key in ('nodes', 'edges', 'hyperedges')}
for key in ('nodes', 'edges'):
    for value in semantic[key]:
        value['_origin'] = 'semantic'
save('.graphify_semantic.json', semantic)
detected = detect(root, extra_excludes=_read_build_excludes(out_path()), gitignore=_read_build_gitignore(out_path()))
save('.graphify_detect.json', detected)
ast = extract([Path(p) for p in detected['files']['code']], cache_root=root, root=root)
save('.graphify_ast.json', ast)
nodes = {node['id']: node for node in ast['nodes']}
for node in semantic['nodes']:
    nodes.setdefault(node['id'], node)
extraction = {'nodes': list(nodes.values()), 'edges': ast['edges'] + semantic['edges'],
              'hyperedges': semantic['hyperedges'], 'input_tokens': 0, 'output_tokens': 0,
              'usage_available': False}
save('.graphify_extract.json', extraction)
graph = build_from_json(extraction, root=str(root), directed=False)
if not graph.number_of_nodes():
    raise ValueError('Empty graph; existing outputs preserved')
communities = cluster(graph)
cohesion = score_all(graph, communities)
gods, surprises = god_nodes(graph), surprising_connections(graph, communities)
labels = {key: 'Community ' + str(key) for key in communities}
questions = suggest_questions(graph, communities, labels)
if not to_json(graph, communities, str(out / 'graph.json'), force=False):
    raise ValueError('Shrink guard rejected graph replacement')
report = generate(graph, communities, cohesion, labels, gods, surprises, detected,
                  {'input': 0, 'output': 0}, str(root), suggested_questions=questions)
(out / 'GRAPH_REPORT.md').write_text(report, encoding='utf-8')
save('.graphify_analysis.json', {'communities': {str(k): v for k, v in communities.items()},
    'cohesion': {str(k): v for k, v in cohesion.items()}, 'gods': gods, 'surprises': surprises, 'questions': questions})
diagnostic = diagnose_extraction(extraction, directed=False, root=str(root))
save('graph-health.json', diagnostic)
print(format_diagnostic_report(diagnostic))
print(json.dumps({'nodes': graph.number_of_nodes(), 'edges': graph.number_of_edges(),
    'communities': {str(k): {'size': len(v), 'cohesion': cohesion[k],
        'labels': [graph.nodes[n].get('label', n) for n in v][:12]} for k, v in communities.items()}}, ensure_ascii=False))
