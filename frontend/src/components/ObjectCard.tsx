import "./ObjectCard.css"

export const ObjectCard = ({name, type, description,id,onSelect}:{name:string, type:string, description:string,id:string,onSelect:(name:string, type:string, description:string,id:string) => void}) =>{
    

    return(
        <button className="objectCard" onClick={() => onSelect(name,type,description,id)}>
            <h3> {name} </h3>
            <p> {type} </p>
        </button>
    )


}