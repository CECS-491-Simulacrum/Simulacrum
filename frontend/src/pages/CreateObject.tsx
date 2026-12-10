import "./CreateObject.css"
import type { SelectedObject } from "../types/SelectedObject"


export const CreateObject = ({selectedObject}:{selectedObject: SelectedObject | null}) =>{
    

    return(
        <>
        <h1>{selectedObject ? "Edit Object" : "Create Object"}</h1>
        <div className="createObjectForm">
            <div className="formField">
                <label htmlFor="objectName">Object Name</label>
                <input type="text" defaultValue={selectedObject?.name}/>
            </div>
            <div className="formField"> 
                <label htmlFor="objectType">Object Type</label>
                <select id="objectType" defaultValue={selectedObject?.type}>
                    <option value="Character">Character</option>
                    <option value="NPC">NPC</option>
                    <option value="Town">Town</option>
                    <option value="Location">Location</option>
                    <option value="Item">Item</option>
                </select>
            </div>
            <div className="formField">
                <label htmlFor="description">description</label>
                <textarea id="description" rows={4} placeholder="Put your description here..." defaultValue={selectedObject?.description}></textarea>
            </div>
            <div className="formButtons">
                <button type="button">{selectedObject ? "Save" : "Create"}</button>
                <button type="button">Cancel</button>


            </div>
        </div>

        </>
        
    )

}