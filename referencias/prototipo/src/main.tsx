import React, { useState } from "react";
import { createRoot } from "react-dom/client";
import { AESE } from "./aese/AESE";
import { PowerBI } from "./aese/PowerBI";
import { Scorm } from "./aese/Scorm";
import "./index.css";

function Prototype() {
  const [view, setView] = useState("AESE");
  return <><nav aria-label="Vistas del prototipo exportado" style={{position:"sticky",top:0,zIndex:9999,display:"flex",gap:8,padding:"7px 16px",alignItems:"center",background:"#10383d",color:"#fff",fontFamily:"sans-serif",fontSize:12}}>
    <strong style={{marginRight:12}}>AESE · Prototipo</strong>
    {["AESE","Power BI","SCORM"].map(name=><button key={name} onClick={()=>setView(name)} aria-pressed={view===name} style={{border:"1px solid #709b98",borderRadius:5,padding:"5px 12px",cursor:"pointer",background:view===name?"#e1eee6":"transparent",color:view===name?"#10383d":"#fff"}}>{name}</button>)}
    <span style={{marginLeft:"auto"}}>Datos ficticios · cambios temporales · sin integraciones</span>
  </nav><div hidden={view!=="AESE"}><AESE/></div><div hidden={view!=="Power BI"}><PowerBI/></div><div hidden={view!=="SCORM"}><Scorm/></div></>;
}
createRoot(document.getElementById("root")!).render(<Prototype/>);
