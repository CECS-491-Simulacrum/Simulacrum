import type { SelectedObject } from "../types/SelectedObject"
import "./ObjectPage.css"

export const ObjectPage = ({selectedObject, setCurrentPage}:{selectedObject:SelectedObject | null, setCurrentPage:(page: string) => void}) => {
    return(
        //outer
        <div>
            <div className="objectHeader">
                <div className="objectImage"></div>


                <div className="objectInfo">
                    <h1>{selectedObject?.name}</h1>
                    <h2>Stats</h2>
                    <p>{selectedObject?.type}</p>
                </div>
            </div>

            <div className="objectDescription">
                <h2>Description</h2>
                <p>{selectedObject?.description}</p>
                <button className="backButton" onClick={() => setCurrentPage("Dashboard")}> Go to DashBoard</button>
            </div>
            
        
        </div>

    )
    
}