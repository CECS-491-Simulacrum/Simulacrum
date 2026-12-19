import "./ObjectEditor.css"
import { useState } from "react"
import { patchObject, deleteObject } from '../services/objectService'
import type { Dispatch, SetStateAction } from "react"
import type { ObjectTypeDto, ObjectDto } from '../services/objectService'

type ObjectEditorProps = {
    // required to navigate back to dataview
    selectedObject: ObjectDto | null;
    selectedObjectType: ObjectTypeDto | null;

    // update info after save
    setSelectedObject: (object: ObjectDto | null) => void;
    setObjectsByType: Dispatch<SetStateAction<ObjectDto[]>>; // add to list if new

    setCurrentPage: (page: string) => void;
}

// Object page editor temporary
export const ObjectEditor = ( {selectedObject, 
    selectedObjectType, setSelectedObject, setObjectsByType, setCurrentPage} : ObjectEditorProps) => {


    // TEMPORARY, title should be easier to find in the schema?
    // returns the title property and its value from the selectedobject
    const findTitle = () => {
        const titleProperty =
            selectedObjectType?.configuration?.propertyDefinitions.find(
            property => property.isSystem && property.name === "Title"
        );

        let title = titleProperty?.id
            ? selectedObject?.properties?.find(value => value.propertyId === titleProperty.id)?.text ?? "" : "";
            
        return { titleProperty, title } ;
    }


    // Object manipulation occurs on the temporary object first.
    const [tempObject, setTempObject] = useState({
        id: selectedObject?.id ?? "",
        title: findTitle().title,
        textContent: selectedObject?.textContent ?? "",
        objectType: selectedObjectType
    })


    // State of previous page needs to be tracked. Temporary navigation
    const handleNavigation = () => {
        setCurrentPage("ObjectTypeDataview");
    }


    // Perform when updating existing object
    const handleUpdate = async () => {
        if (tempObject.id !== ""){
            try {
                if (!selectedObject?.id) {throw new Error("object ID is missing")};

                const { titleProperty } = findTitle();
                const title = tempObject.title.trim();

                // should not be empty because each object has a title property
                if (title && !titleProperty?.id) {
                    throw new Error("Title property ID is missing");
                }

                // properties are conditionally included to the patch request
                const updatedObject = await patchObject(selectedObject.id, {
                    textContent: tempObject.textContent,
                    ...(title && titleProperty?.id
                        ? {
                            properties: [{
                                propertyId: titleProperty.id,
                                kind: "text",
                                text: title,
                            }],
                        }
                        : {}),
                });

                setSelectedObject(updatedObject);

                // update existing object within the list
                setObjectsByType((prev) => 
                    prev.map(object => object.id === updatedObject.id ? updatedObject : object));

                handleNavigation();

            } catch (error) {
                console.error("Could not save object:", error);
            }
        }
        // Handle new Object
        else { console.log("this isnt an existing object")}
    }


    const handleDelete = async () => {
        const id = tempObject.id;

        if (id !== "") {
            try {
                await deleteObject(id);

                // update view of objects list and selected object
                setObjectsByType(previous => previous.filter(object => object.id !== id))
                setSelectedObject(null);
            }
            catch (error) {
                console.error("object could not be deleted", error)
            }
            
            handleNavigation();
        }
        else("ur trying to delete a non existing object")
    }


    return(
        <>
        {/*<h1>{selectedObject ? "Edit Object" : "Create Object"}</h1>*/}
        <div className="createObjectForm">
            <div className="formField">
                <label htmlFor="objectName">Object Name</label>
                <input type="text" id="objectName" placeholder="Untitled" value={tempObject.title} onChange={
                    (e) => setTempObject(prev => ({...prev, title: e.target.value}))
                }/>
            </div>

            {/* Object type has to be defined before creation. 
                Object creation occurs in the database already once "+ New " is clicked on

            <div className="formField"> 
                <label htmlFor="objectType">Object Type</label>
                <select id="objectType" value={objectType} onChange={(e) => setObjectType(e.target.value)}>
                    <option value="Character">Character</option>
                    <option value="NPC">NPC</option>
                    <option value="Town">Town</option>
                    <option value="Location">Location</option>
                    <option value="Item">Item</option>
                </select>
            </div>
            */}

            <div className="formField">
                <label htmlFor="description">Description</label>
                <textarea id="description" rows={4} placeholder="Put your description here..." 
                    value={tempObject.textContent} onChange={
                        (e) => setTempObject(prev => ({...prev, textContent: e.target.value}))
                    }></textarea>
            </div>
            
            <div className="formButtons">
                <button type="button" onClick={handleUpdate}> Save </button>
                <button type="button" onClick={handleNavigation}> Cancel </button>

                {(tempObject.id !== "") && (<button type="button" onClick={handleDelete}>Delete</button>)}


            </div>
        </div>
        </>
    )
}