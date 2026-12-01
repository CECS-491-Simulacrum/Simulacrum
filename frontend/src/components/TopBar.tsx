import "./TopBarStyle.css"


export const TopBar = ({currentPage, setCurrentPage}:{currentPage:string, setCurrentPage:(page: string) => void} ) =>  {

    

    return (
        <nav className="TopBar">
            <button > Simmulacrum </button>
            <button onClick={() => setCurrentPage("Dashboard")}> Dashboard </button>
            <button onClick={() => setCurrentPage("Character")}> Character </button>

            <p>Current page = {currentPage}</p>
        </nav>
    )
}