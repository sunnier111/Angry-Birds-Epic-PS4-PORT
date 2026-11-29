import json
from pathlib import Path
from datetime import datetime, timezone
from graphify.build import build_from_json
from graphify.analyze import suggest_questions
from graphify.report import generate
from graphify.export import to_json
from graphify.detect import save_manifest
from graphify.cli import _stamped_manifest_files

root = Path.cwd()
out = root / 'graphify-out'
read = lambda n: json.loads((out / n).read_text(encoding='utf-8'))
extraction, detection, analysis = read('.graphify_extract.json'), read('.graphify_detect.json'), read('.graphify_analysis.json')
graph = build_from_json(extraction, root=str(root), directed=False)
communities = {int(k): v for k, v in analysis['communities'].items()}
cohesion = {int(k): v for k, v in analysis['cohesion'].items()}
names = [
    'Przygotowanie danych Python', 'Edytor i rdzen kursora', 'Testy cyklu profilu', 'Uslugi profilu',
    'Lokalne zasoby testowe', 'Mostek wejscia Unity', 'Cele i granice dowodow', 'Jezyki systemowe',
    'Atrapy zapisu Unity', 'Uruchomienie przez orbis-win', 'Ochrona buildow i zapisow', 'Adaptacja projektu i CJK',
    'Atrapy ladowania Unity', 'Zaleznosci testow', 'Zapis lokalny', 'Fonty i loadery testowe',
    'Walidacja wejsc Wine', 'Kontynuacja i audyt API', 'Android JNI', 'Porownanie kompilacji',
    'Natywna probka ABI', 'Porownanie backendow', 'Kod budowania Unity', 'Przestrzen nazw wejscia',
    'Blokady crona', 'Odczyt danych gry', 'Granica WWW Unity', 'Powiazania i braki zasobow',
    'Atrapy logowania', 'Ochrona adaptacji', 'Historyczna sciezka FPKG', 'Testy launchera',
    'Projekt testow wejscia', 'Projekt testow zasobow', 'Operatory obiektow Unity', 'Projekt testow lokalizacji',
    'Projekt testow kursora', 'Projekt testow profilu', 'Projekt testow zapisu', 'Projekt kontroli API',
    'Projekt audytu danych', 'Projekt audytu kompilacji', 'Pobieranie narzedzi', 'Transformacje projektu',
    'Launcher builda', 'Lokalizowanie OpenOrbis', 'Kontrola gotowosci', 'Pakowanie narzedzi',
    'Proba polaczenia konsoli', 'Proba kompilacji OpenOrbis', 'Integralnosc referencji'
]
assert len(names) == len(communities)
labels = {i: label for i, label in enumerate(names)}
questions = suggest_questions(graph, communities, labels)
report = generate(graph, communities, cohesion, labels, analysis['gods'], analysis['surprises'], detection,
                  {'input': 0, 'output': 0}, str(root), suggested_questions=questions)
note = '''> Scope: tooling and documentation only; Game, SDKs, reports and build outputs excluded.
> Coverage: 59 input files. AST emitted no symbols for 14 data/project/top-level files.
> Token usage: unavailable from the host agent; zero counters below are placeholders, not measured cost.
> Integrity: raw extraction has 125 edges with undeclared endpoints and 13 same-pair undirected collapses.
> The graph builder adds external reference nodes; these links and simplified parallel relations require source review.
> Execution: no Unity game import/build, Wine runtime or console gameplay was performed.
> Historical native-Unity guidance coexists with the current selected orbis-win experiment; ambiguous links remain marked.

'''
(out / 'GRAPH_REPORT.md').write_text(note + report, encoding='utf-8')
(out / '.graphify_labels.json').write_text(json.dumps(labels, ensure_ascii=False), encoding='utf-8')
if not to_json(graph, communities, str(out / 'graph.json'), community_labels=labels):
    raise ValueError('Graph write guard rejected labeling')
analysis['questions'] = questions
(out / '.graphify_analysis.json').write_text(json.dumps(analysis, ensure_ascii=False), encoding='utf-8')
files = _stamped_manifest_files(detection['files'], extraction, root, partial_source_files=set())
scan = {file for values in detection['files'].values() for file in values}
save_manifest(files, root=str(root), scan_corpus=scan)
cost = read('cost.json') if (out / 'cost.json').exists() else {'runs': [], 'total_input_tokens': 0, 'total_output_tokens': 0}
cost['runs'].append({'date': datetime.now(timezone.utc).isoformat(), 'input_tokens': 0, 'output_tokens': 0,
                     'usage_available': False, 'note': 'Host-agent usage not exposed; placeholder counters.', 'files': detection['total_files']})
cost['usage_available'] = False
(out / 'cost.json').write_text(json.dumps(cost, indent=2), encoding='utf-8')
print(json.dumps({'nodes': graph.number_of_nodes(), 'edges': graph.number_of_edges(), 'communities': len(communities),
                  'usage_available': False, 'labels_written': len(labels)}))
