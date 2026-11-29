Shader "EpicPort/SelectionEdge" {
 Properties { _MainTex ("Mask", 2D) = "black" {} _Color ("Contour", Color) = (1,1,1,1) _OutlineStep ("Outline UV distance", Vector) = (.01,.01,0,0) }
 SubShader { Pass {
  Cull Off ZWrite Off ZTest Always
  CGPROGRAM
  #pragma vertex vert_img
  #pragma fragment frag
  #include "UnityCG.cginc"
  float4 _OutlineStep; sampler2D _MainTex; float4 _MainTex_TexelSize; fixed4 _Color;
  fixed4 frag(v2f_img i) : SV_Target {
   float2 d=_OutlineStep.xy;
   float a=0;
   for(int n=0;n<16;n++) { float angle=n*0.392699082; a=max(a,tex2D(_MainTex,i.uv+float2(cos(angle),sin(angle))*d).a); }
   return fixed4(_Color.rgb, _Color.a*saturate(a-tex2D(_MainTex,i.uv).a));
  }
  ENDCG
 } }
}
