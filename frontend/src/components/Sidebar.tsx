import "./SidebarStyle.css"
import { patchObject } from "../services/objectService.ts";
import type { ObjectTypeDto } from "../services/objectService.ts";


export const Sidebar = ({objectTypes}: {objectTypes: ObjectTypeDto[]} ) => {

    //const getObjectTypeList = (objectTypes) => {}

    return (
        <>
        <aside className="sidebar">
            
            <h2>Knowledge</h2>
            <ul>
                {objectTypes.map(type => (<li key={type.id}> 
                    {type.configuration?.pluralName ? type.configuration?.pluralName: type.name } </li>))}
                
                {/*
                <li>Characters</li>
                <li>Quick Captures</li>
                <li>Locations</li>
                <li>Factions</li>
                <li>Tags</li>
                <li>Files</li>
                */}
            </ul>
        </aside>

        </>
    )
}