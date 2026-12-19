import { TopBar } from './components/TopBar'
import { Sidebar } from './components/Sidebar'
import { useEffect, useState } from 'react'
import { Dashboard } from './pages/Dashboard'
import { Character } from './pages/Character'
import { ObjectPage } from './pages/ObjectPage'
import type { SelectedObject } from './types/SelectedObject'
import { ObjectEditor } from './pages/ObjectEditor'
import { ObjectTypeDataview } from './pages/ObjectTypeDataview'

import { getCurrentWorkspace, getObjectTypes } from './services/objectService'
import type { WorkspaceDto, ObjectTypeDto, ObjectDto} from './services/objectService'

import './App.css'


/* What the front page sees*/
function App() {
  
  // Workspace information
  const [workspace, setWorkspace] = useState<WorkspaceDto | null>(null);
  const [objectTypes, setObjectTypes] = useState<ObjectTypeDto[]>([]);
  
  // For object type dataview page
  const [objectsByType, setObjectsByType] = useState<ObjectDto[]>([]); // contain objects of the current type
  const [selectedObject, setSelectedObject] = useState<ObjectDto | null>(null)
  const [selectedObjectType, setSelectedObjectType] = useState<ObjectTypeDto | null>(null);
  
  // navigation
  const [currentPage, setCurrentPage] = useState("Dashboard")

  useEffect(() => {
    // Cleanup will help prevent setting workspace when component is unmounted
    let active = true;

    async function loadWorkspace() {
      try {
        const workspace = await getCurrentWorkspace();

        // Temporary bc API contract allows null workspace ID (to be fixed in the backend)
        if (!workspace.id) {
          throw new Error("Workspace ID is missing");
        }

        const objectTypes = await getObjectTypes(workspace.id)

        if (active) {
          setWorkspace(workspace); 
          setObjectTypes(objectTypes);
        }
      }
      catch (error) {
        console.error("No workspace data was loaded.", error);
      }
    }

    loadWorkspace();

    return () => {
      active = false; // Accessible by closure
    };
  }, []);

  const switchPage = () =>{
    switch (currentPage){
      case "Dashboard":
        return (<Dashboard setCurrentPage={setCurrentPage} setSelectedObject={setSelectedObject} />)
      
      case "Character":
        return (<Character/>)
      
      case "Object":
        return (<ObjectPage selectedObject={selectedObject} setCurrentPage={setCurrentPage} />)

      case "ObjectEditor":
        return (<ObjectEditor selectedObject={selectedObject} 
                  selectedObjectType={selectedObjectType} 
                  setSelectedObject={setSelectedObject} 
                  setObjectsByType={setObjectsByType} 
                  setCurrentPage={setCurrentPage}/>)

      case "ObjectTypeDataview":
        return (<ObjectTypeDataview selectedObjectType={selectedObjectType} 
                  objectsByType={objectsByType} 
                  setObjectsByType={setObjectsByType}
                  setCurrentPage={setCurrentPage} 
                  setSelectedObject={setSelectedObject}/>)

      default:
        return <h1>Page not found</h1>
    }

  }
  return (
    <>
    <div className = "parent">
      <Sidebar setCurrentPage={setCurrentPage} setObjectsByType={setObjectsByType} objectTypes={objectTypes} setSelectedObjectType={setSelectedObjectType}/> 
      <div className='workspace'>
        <TopBar currentPage={currentPage} setCurrentPage={setCurrentPage}/>

        <main className={"mainContent"}> {switchPage()} </main>
      </div>
    </div>
    
    </>
  )
}

export default App