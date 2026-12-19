import type { Dispatch, SetStateAction } from "react"
import type { SelectedObject } from "../types/SelectedObject"
import type { ObjectTypeDto, ObjectDto } from "../services/objectService"
import { createObject } from "../services/objectService"
import { ObjectCard } from "../components/ObjectCard"

// giant prop {setCurrentPage, setSelectedObject, tempObject, setTempObject}:{setCurrentPage:(page: string) => void, setSelectedObject:(object: SelectedObject | null) => void, tempObject: SelectedObject[],setTempObject: React.Dispatch<React.SetStateAction<SelectedObject[]>>}

type ObjectTypeDataViewProps = {
    selectedObjectType: ObjectTypeDto | null
    objectsByType: ObjectDto[];
    setCurrentPage: (page: string) => void;
    setObjectsByType: Dispatch<SetStateAction<ObjectDto[]>>;
    setSelectedObject:(object: ObjectDto | null) => void;
}

export const ObjectTypeDataview = ({selectedObjectType, objectsByType, setCurrentPage, setObjectsByType, setSelectedObject} : ObjectTypeDataViewProps) => {

    // Todo: backend needs to make the title property more accessible. it displays only text content for now
    

    const handleNavigation = async() => {
        setCurrentPage("ObjectEditor");
    }

    // Create a object in the database with empty information, then navigate to object editor.
    const handleNewObject = async() => {
        try {
            if (selectedObjectType?.id) { 
                const newObject = await createObject(selectedObjectType.id); 
                setSelectedObject(newObject);
                setObjectsByType(previous => [...previous, newObject]);
                handleNavigation();
            }
            else { throw new Error("this object type got no id"); }
            
        } catch (error) { console.error("could not create object:", error) }
    }

    const pageTitle = selectedObjectType?.configuration?.pluralName || selectedObjectType?.name || "Object Dataview";

    return(
        <div>
            <h1>{pageTitle } </h1>
            
            <button className="backButton" onClick={() => handleNewObject()}>+ New</button>

            <div className="dataviewObject">
                {selectedObjectType && objectsByType.map((object) => (
                    <ObjectCard 
                        object={object}
                        setSelectedObject={setSelectedObject} 
                        selectedObjectType={selectedObjectType} 
                        setCurrentPage={setCurrentPage}
                    />
                ))}
                    

            </div>
        </div>

    )
}