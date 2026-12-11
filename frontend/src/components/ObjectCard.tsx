import "./ObjectCard.css"

export const ObjectCard = ({name, type, description,onSelect}:{name:string, type:string, description:string,onSelect:(name:string, type:string, description:string) => void}) =>{
    

    return(
        <button className="objectCard" onClick={() => onSelect(name,type,description)}>
            <h3> {name} </h3>
            <p> {type} </p>
        </button>
    )


}