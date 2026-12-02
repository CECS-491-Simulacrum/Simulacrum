import "./CreateObject.css"



export const CreateObject = () =>{
    

    return(
        <>
        <h1>Create Object</h1>
        <div className="createObjectForm">
            <div className="formField">
                <label htmlFor="objectName">Object Name</label>
                <input type="text" id="objectName"/>
            </div>
            <div className="formField"> 
                <label htmlFor="objectType">Object Type</label>
                <select id="objectType">
                    <option value="Character">Character</option>
                    <option value="NPC">NPC</option>
                    <option value="Town">Town</option>
                    <option value="Location">Location</option>
                    <option value="Item">Item</option>
                </select>
            </div>
            <div className="formField">
                <label htmlFor="description">description</label>
                <textarea id="description" rows={4} placeholder="Put your description here..."></textarea>
            </div>
            <div className="formButtons">
                <button type="button">Create</button>
                <button type="button">Cancel</button>


            </div>
        </div>

        </>
        
    )

}