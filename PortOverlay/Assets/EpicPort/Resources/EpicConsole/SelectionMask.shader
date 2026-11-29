Shader "EpicPort/SelectionMask" {
 Properties { _MainTex ("Texture", 2D) = "white" {} _Cutoff ("Alpha threshold", Float) = .15 }
 SubShader { Pass {
  Cull Off ZWrite Off ZTest Always
  Blend One One BlendOp Max
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  float _Cutoff; sampler2D _MainTex; float4 _MainTex_ST;
  struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float alpha : TEXCOORD1; };
  v2f vert(appdata_full v) { v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=TRANSFORM_TEX(v.texcoord,_MainTex); o.alpha=v.color.a; return o; }
  fixed4 frag(v2f i) : SV_Target { float a=step(_Cutoff,tex2D(_MainTex,i.uv).a*i.alpha); return a; }
  ENDCG
 } }
}
