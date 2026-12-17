import { TopBar } from './components/TopBar'
import { Sidebar } from './components/Sidebar'
import { useEffect, useState } from 'react'
import { Dashboard } from './pages/Dashboard'
import { Character } from './pages/Character'
import { ObjectPage } from './pages/ObjectPage'
import type { SelectedObject } from './types/SelectedObject'
import { CreateObject } from './pages/CreateObject'
import { ObjectTypeDataview } from './pages/ObjectTypeDataview'
import { getCurrentWorkspace, type WorkspaceDto, type ObjectTypeDto, getObjectTypes} from './services/objectService'
import './App.css'


/* What the front page sees*/
function App() {
  
  const [workspace, setWorkspace] = useState<WorkspaceDto | null>(null);
  const [objectTypes, setObjectTypes] = useState<ObjectTypeDto[]>([]);

  const [currentPage, setCurrentPage] = useState("Dashboard")
  const [selectedObject,setSelectedObject] = useState<SelectedObject | null>(null)
  const [tempObject,setTempObject] = useState<SelectedObject[]> ([])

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

      case "CreateObject":
        return (<CreateObject selectedObject={selectedObject} setTempObject={setTempObject} setCurrentPage={setCurrentPage}/>)

      case "ObjectTypeDataview":
        return (<ObjectTypeDataview setCurrentPage={setCurrentPage} setSelectedObject={setSelectedObject} tempObject={tempObject} setTempObject={setTempObject}/>)

      default:
        return <h1>Page not found</h1>
    }

  }
  return (
    <>
    <div className = "parent">
      <Sidebar objectTypes={objectTypes}/> 
      <div className='workspace'>
        <TopBar currentPage={currentPage} setCurrentPage={setCurrentPage}/>

        <main className={"mainContent"}> {switchPage()} </main>
      </div>
    </div>
    
    </>
  )
}

export default App