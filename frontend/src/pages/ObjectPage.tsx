import type { SelectedObject } from "../types/SelectedObject"
import "./ObjectPage.css"
import { ObjectEditor } from "./ObjectEditor";
import type { ObjectDto } from "../services/objectService";

type ObjectPageProps = {
    selectedObject: ObjectDto | null;
    setCurrentPage:(page: string) => void};

// Currently unused. ObjectEditor should be embedded here later
export const ObjectPage = ({selectedObject, setCurrentPage}: ObjectPageProps) => {
    
    return(
        //outer
        <div>
            <div className="objectHeader">
                <div className="objectImage"></div>


                
                <div className="objectInfo">
                    {/*<h1>{selectedObject?.name}</h1>*/}
                    <h2>Stats</h2>
                    <p>{selectedObject?.textContent}</p>
                </div>
                
                

            </div>

            {/*
            <div className="objectDescription">
                <h2>Description</h2>
                <p>{selectedObject?.description}</p>
                <button className="backButton" onClick={() => setCurrentPage("Dashboard")}> Go to DashBoard</button>
            </div>

            */}
            
        
        </div>

    )
    
}