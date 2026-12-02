import "./dashboard.css"
import { ObjectCard } from "../components/ObjectCard"
import { useState } from "react"

export const Dashboard = ({setCurrentPage}:{setCurrentPage:(page: string) => void}) =>{
    
    const  [selectedObject,setSelectedObject] = useState("")

    const handleObjectSelect = (name:string) =>{
        setSelectedObject(name)
        setCurrentPage("Object")
    }

    
    return(
        <div>
            <h1>Dashboard</h1>
            <div className="dashboardSections">
            <section >
                <h2>Pinned Objects</h2>
                <ObjectCard name="Cricket" type="Character" onSelect={handleObjectSelect}/>
                <ObjectCard name="LongBeach" type="Town" onSelect={handleObjectSelect}/>
            </section>
            <section>
                <h2>Recent Objects</h2>
                <ObjectCard name="Wowie" type="NPC" onSelect={handleObjectSelect}/>
                <ObjectCard name="California" type="Location" onSelect={handleObjectSelect}/>
            </section>
            </div>
            <p> {selectedObject  !== "" ? `current object = ${selectedObject}`: "Select an Object"}</p>
        </div>
    )


}