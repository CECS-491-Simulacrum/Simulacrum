import "./Dashboard.css"
import { ObjectCard } from "../components/ObjectCard"
import type { SelectedObject } from "../types/SelectedObject"

export const Dashboard = ({setCurrentPage, setSelectedObject}:{setCurrentPage:(page: string) => void, setSelectedObject:(object: SelectedObject) => void}) =>{
    
    

    const handleObjectSelect = (name:string, type:string, description:string, id:string) =>{
        setSelectedObject({name, type, description,id})
        setCurrentPage("Object")
    }

    const objects: SelectedObject[] = [
        {name: "Cricket", type:"Character" ,description:"This is a character. They are a bird",id: "cricket-1"},
        {name:"LongBeach", type:"Town", description:"This is a town",id: "Longbeach-1"},
        {name:"Wowie", type:"NPC", description:"This is a NPC",id: "Wowie-1"},
        {name:"California", type:"Location", description:"This is a Location",id: "Cali-1"}



    ]

    return(
        <div>
            <div className="dashboardHeader">
                <h1>Dashboard</h1>
                {/* ObjectType is null upon app initialization, object creation outside dataview should not be handled yet
                <button onClick={() => setCurrentPage("CreateObject")}> Create Object</button>
                */}

            </div>

            {/* Conflicts with current logic
            <div className="dashboardSections">
            <section >
                <h2>Pinned Objects</h2>
                {objects.slice(0,2).map((object) => <ObjectCard key={object.name} name={object.name} type={object.type} description={object.description} id={object.id} onSelect={handleObjectSelect}/>)}
                
            </section>
            <section>
                <h2>Recent Objects</h2>
                {objects.slice(2,4).map((object) => <ObjectCard key={object.name} name={object.name} type={object.type} description={object.description} id={object.id} onSelect={handleObjectSelect}/>)}
            </section>
            </div>

            */}

            {
                /* Navigation should now be handled on the sidebar 
                <button onClick={() => setCurrentPage("ObjectDataview")}>
                    Open Dataview
                </button> 
                */
            }
            
            
            
        </div>
    )


}