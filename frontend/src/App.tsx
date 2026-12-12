import { TopBar } from './components/TopBar'
import { Sidebar } from './components/Sidebar'
import { useState } from 'react'
import { Dashboard } from './pages/Dashboard'
import { Character } from './pages/Character'
import { ObjectPage } from './pages/ObjectPage'
import type { SelectedObject } from './types/SelectedObject'
import { CreateObject } from './pages/CreateObject'
import { ObjectDataview } from './pages/ObjectDataview'
import './App.css'






/* What the front page sees*/
function App() {
  
  const [currentPage, setCurrentPage] = useState("Dashboard")
  const [selectedObject,setSelectedObject] = useState<SelectedObject | null>(null)
  const [tempObject,setTempObject] = useState<SelectedObject[]> ([])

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

      case "ObjectDataview":
        return (<ObjectDataview setCurrentPage={setCurrentPage} setSelectedObject={setSelectedObject} tempObject={tempObject} setTempObject={setTempObject}/>)

      default:
        return <h1>Page not found</h1>
    }

  }
  return (
    <>
    <div className = "parent">
      <Sidebar/> 
      <div className='workspace'>
        <TopBar currentPage={currentPage} setCurrentPage={setCurrentPage}/>

        <main className={"mainContent"}> {switchPage()} </main>
      </div>
    </div>
    
    </>
  )
}

export default App
