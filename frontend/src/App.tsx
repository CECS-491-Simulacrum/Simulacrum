import { TopBar } from './components/TopBar'
import { Sidebar } from './components/Sidebar'
import { useState } from 'react'
import { Dashboard } from './pages/dashboard'
import { Character } from './pages/character'
import './App.css'

function App() {
  
  const [currentPage, setCurrentPage] = useState("Dashboard")
  const [selectedObject,setSelectedObject] = useState("")

  const switchPage = () =>{
    switch (currentPage){
      case "Dashboard":
        return (<Dashboard setCurrentPage={setCurrentPage} />)
      
      case "Character":
        return (<Character/>)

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
