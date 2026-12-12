import "./CreateObject.css"
import type { SelectedObject } from "../types/SelectedObject"
import { useState } from "react"
import type { Dispatch, SetStateAction } from "react"

export const CreateObject = ({selectedObject, setTempObject, setCurrentPage}:{selectedObject: SelectedObject | null,setCurrentPage: (page: string) => void,setTempObject: Dispatch<SetStateAction<SelectedObject[]>>}) =>{
    
    const [objectName, setObjectName] = useState<string>(selectedObject?.name ?? "")
    const [objectType, setObjectType] = useState<string>(selectedObject?.type ?? "Character")
    const [objectDescription, setObjectDescription] = useState<string>(selectedObject?.description ?? "")

    const handleSave = () => {
        if (selectedObject){
            setTempObject((previousObject) => previousObject.map((object) => object.id === selectedObject.id ? {...object, name:objectName, type:objectType, description:objectDescription }: object))
            setCurrentPage("ObjectDataview")
        }
        else{
            const newObject: SelectedObject = {
                id: crypto.randomUUID(),
                name: objectName,
                type: objectType,
                description: objectDescription
            }

            setTempObject((previousObject) => [...previousObject, newObject])
            setCurrentPage("ObjectDataview")
        }
    }

    const handleCancel = () => {
        setCurrentPage("ObjectDataview")
    }

    const handleDelete = () => {
        if (selectedObject){
            setTempObject((previousObject) => previousObject.filter((object) => object.id !== selectedObject.id))
            setCurrentPage("ObjectDataview")
        }

    }

    return(
        <>
        <h1>{selectedObject ? "Edit Object" : "Create Object"}</h1>
        <div className="createObjectForm">
            <div className="formField">
                <label htmlFor="objectName">Object Name</label>
                <input type="text" id="objectName" value={objectName} onChange={(e) => setObjectName(e.target.value)}/>
            </div>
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
            <div className="formField">
                <label htmlFor="description">Description</label>
                <textarea id="description" rows={4} placeholder="Put your description here..." value={objectDescription} onChange={(e) => setObjectDescription(e.target.value)}></textarea>
            </div>
            <div className="formButtons">
                <button type="button" onClick={handleSave}>{selectedObject ? "Save" : "Create"}</button>
                <button type="button" onClick={handleCancel}>Cancel</button>

                {selectedObject && (<button type="button" onClick={handleDelete}>Delete</button>)}


            </div>
        </div>

        </>
        
    )

}