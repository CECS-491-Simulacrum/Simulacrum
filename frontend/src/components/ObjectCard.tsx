import "./ObjectCard.css"

export const ObjectCard = ({name, type, onSelect}:{name:string, type:string, onSelect:(name:string) => void}) =>{
    

    return(
        <button className="objectCard" onClick={() => onSelect(name)}>
            <h3> {name} </h3>
            <p> {type} </p>
        </button>
    )


}