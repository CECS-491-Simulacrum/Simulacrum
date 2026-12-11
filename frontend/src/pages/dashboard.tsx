import "./Dashboard.css"
import { ObjectCard } from "../components/ObjectCard"
import type { SelectedObject } from "../types/SelectedObject"

export const Dashboard = ({setCurrentPage, selectedObject, setSelectedObject}:{setCurrentPage:(page: string) => void, selectedObject:SelectedObject | null, setSelectedObject:(object: SelectedObject) => void}) =>{
    
    

    const handleObjectSelect = (name:string, type:string, description:string) =>{
        setSelectedObject({name, type, description})
        setCurrentPage("Object")
    }

    const objects: SelectedObject[] = [
        {name: "Cricket", type:"Character" ,description:"This is a character. They are a bird"},
        {name:"LongBeach", type:"Town", description:"This is a town"},
        {name:"Wowie", type:"NPC", description:"This is a NPC"},
        {name:"California", type:"Location", description:"This is a Location"}



    ]


    return(
        <div>
            <div className="dashboardHeader">
                <h1>Dashboard</h1>
                <button onClick={() => setCurrentPage("CreateObject")}> Create Object</button>
            </div>

            <div className="dashboardSections">
            <section >
                <h2>Pinned Objects</h2>
                {objects.slice(0,2).map((object) => <ObjectCard key={object.name} name={object.name} type={object.type} description={object.description} onSelect={handleObjectSelect}/>)}
                
            </section>
            <section>
                <h2>Recent Objects</h2>
                {objects.slice(2,4).map((object) => <ObjectCard key={object.name} name={object.name} type={object.type} description={object.description} onSelect={handleObjectSelect}/>)}
            </section>
            </div>
            <button onClick={() => setCurrentPage("ObjectDataview")}>
                Open Dataview
            </button>
            
        </div>
    )


}