import "./SidebarStyle.css"
import type { ObjectDto, ObjectTypeDto } from "../services/objectService.ts";
import { getObjectsByType } from "../services/objectService.ts";

type SidebarProps = {
    objectTypes: ObjectTypeDto[];
    setCurrentPage: (page: string) => void;
    setObjectsByType: (objects: ObjectDto[]) => void;
    setSelectedObjectType: (objectType: ObjectTypeDto | null) => void;
}

export const Sidebar = ({setCurrentPage, setObjectsByType, objectTypes, setSelectedObjectType}: SidebarProps ) => {

    // Clicking on an object type should navigate to its dataview
    const handleNavigation = async (type: ObjectTypeDto) => {

        try {
            // type should not be undefined, this is a temporary fix for now
            if (type.id === undefined) { throw Error("undefined object type id")}
            const objects = await getObjectsByType(type.id);

            // Update selected object types and its containing objects to app component
            setSelectedObjectType(type);
            setObjectsByType(objects);

            setCurrentPage("ObjectTypeDataview");

        } catch (error) {
            console.error("Could not load objects", error);
        }
    };

    return (
        <>
        <aside className="sidebar">
            
            <h2>Knowledge</h2>
            <ul>
                {objectTypes.map(type => (<li key={type.id} onClick={() => handleNavigation(type)}> 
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