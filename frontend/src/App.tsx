import { TopBar } from './components/TopBar'
import { Sidebar } from './components/Sidebar'
import { useState } from 'react'
import { Dashboard } from './pages/dashboard'
import { Character } from './pages/character'
import { ObjectPage } from './pages/ObjectPage'
import type { SelectedObject } from './types/SelectedObject'
import './App.css'






/* What the front page sees*/
function App() {
  
  const [currentPage, setCurrentPage] = useState("Dashboard")
  const [selectedObject,setSelectedObject] = useState<SelectedObject | null>(null)

  const switchPage = () =>{
    switch (currentPage){
      case "Dashboard":
        return (<Dashboard setCurrentPage={setCurrentPage} setSelectedObject={setSelectedObject} selectedObject={selectedObject}/>)
      
      case "Character":
        return (<Character/>)
      
      case "Object":
        return (<ObjectPage selectedObject={selectedObject} setCurrentPage={setCurrentPage} />)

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
