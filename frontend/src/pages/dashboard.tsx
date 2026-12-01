import "./dashboard.css"

export const Dashboard = () =>{
    

    return(
        <div>
            <h1>Dashboard</h1>
            <div className="dashboardSections">
            <section>
                <h2>Pinned Objects</h2>
                <div>Character</div>
                <div>Town</div>
            </section>
            <section>
                <h2>Recent Objects</h2>
                <div>NPC</div>
                <div>Location</div>
            </section>
            </div>
        </div>
    )


}