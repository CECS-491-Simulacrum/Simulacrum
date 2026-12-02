import type { SelectedObject } from "../types/SelectedObject"

export const ObjectPage = ({selectedObject, setCurrentPage}:{selectedObject:SelectedObject | null, setCurrentPage:(page: string) => void}) => {
    return(
        <>
        <h1>{selectedObject?.name}</h1>
        <p>{selectedObject?.type}</p>
        <p>{selectedObject?.description}</p>
        <button onClick={() => setCurrentPage("Dashboard")}> Go to DashBoard</button>
        </>

    )
    
}