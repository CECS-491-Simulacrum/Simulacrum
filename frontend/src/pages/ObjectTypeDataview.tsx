import type { Dispatch, SetStateAction } from "react"
import type { SelectedObject } from "../types/SelectedObject"

export const ObjectTypeDataview = ({setCurrentPage, setSelectedObject, tempObject,setTempObject}:{setCurrentPage:(page: string) => void, setSelectedObject:(object: SelectedObject | null) => void, tempObject: SelectedObject[],setTempObject: React.Dispatch<React.SetStateAction<SelectedObject[]>>}) => {

    

    const handleNewObject = () => {
    setSelectedObject(null)
    setCurrentPage("CreateObject")
    }

    const handleObjectClick = (object: SelectedObject) =>{
        setSelectedObject(object)
        setCurrentPage("CreateObject")

    }

    return(
        <div>
            <h1>Object Dataview</h1>
            <button onClick={handleNewObject}>+ New</button>
            <div className="dataviewObject" >
                {tempObject.map((object) => (<button key={object.id} onClick={() => handleObjectClick(object)}>{object.name}</button>))}

            </div>
        </div>

    )
}