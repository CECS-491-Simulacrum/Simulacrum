import type { Dispatch, SetStateAction } from "react"
import type { SelectedObject } from "../types/SelectedObject"

export const ObjectDataview = ({setCurrentPage, setSelectedObject, tempObject,setTempObject}:{setCurrentPage:(page: string) => void, setSelectedObject:(object: SelectedObject) => void, tempObject: SelectedObject[],setTempObject: React.Dispatch<React.SetStateAction<SelectedObject[]>>}) => {

    

    const handleNewObject = () => {
        const newObject = {
            name:"Untitled", type:"Character", description:""
        }
        setTempObject([...tempObject,newObject])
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
                {tempObject.map((object, index) => (<button key={index} onClick={() => handleObjectClick(object)}>{object.name}</button>))}

            </div>
        </div>

    )
}