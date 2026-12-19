import "./ObjectCard.css"
import type { ObjectDto, ObjectTypeDto } from "../services/objectService"

//{name, type, description,id,onSelect}:{name:string, type:string, description:string,id:string,onSelect:(name:string, type:string, description:string,id:string) => void}

type ObjectCardProps = {
    object: ObjectDto;
    selectedObjectType: ObjectTypeDto;
    setSelectedObject: (object: ObjectDto) => void;
    setCurrentPage: ( page: string ) => void;
}

export const ObjectCard = ( { object, selectedObjectType, setSelectedObject, setCurrentPage } : ObjectCardProps) =>{
    
    // TEMPORARY, title should be easier to find in the schema?
    // returns the title property and its value
    const findObjectTitle = (object: ObjectDto, selectedObjectType: ObjectTypeDto) => {
        const titleProperty =
            selectedObjectType?.configuration?.propertyDefinitions.find(
            property => property.isSystem && property.name === "Title"
        );

        let title = titleProperty?.id
            ? object?.properties?.find(value => value.propertyId === titleProperty.id)?.text ?? "" : "";
            
        return title;
    }

    const handleNavigation = () => {
        // Update selected object before navigation when the card is clicked
        setSelectedObject(object);
        setCurrentPage("ObjectEditor");
    }

    return(
        <button className="objectCard" onClick={handleNavigation}>
            <h3> {findObjectTitle(object, selectedObjectType) || "Untitled"} </h3>
            <p> {object.textContent} </p>
        </button>
    )


}