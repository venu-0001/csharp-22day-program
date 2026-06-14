let beds = [
    { bedNumber: 1, isOccupied: false },
    { bedNumber: 2, isOccupied: true },
    { bedNumber: 3, isOccupied: false },
    { bedNumber: 4, isOccupied: true },
    { bedNumber: 5, isOccupied: false },
    { bedNumber: 6, isOccupied: false },
    { bedNumber: 7, isOccupied: true },
    { bedNumber: 8, isOccupied: false },
    { bedNumber: 9, isOccupied: true },
    { bedNumber: 10, isOccupied: false },
    { bedNumber: 11, isOccupied: false },
    { bedNumber: 12, isOccupied: false }
];
function renderBeds() {

    let container = document.getElementById("bedContainer");
    let container1 = document.getElementById("my-class");

    container.innerHTML = "";

    let Count = beds.length;
    let occupiedCount = 0;
    for (let i = 0; i < beds.length; i++) {
        if (beds[i].isOccupied) {
            occupiedCount++;
        }
    }
    container1.innerHTML = `
        <h3>Total Beds: ${Count}</h3>
        <h3>Occupied Beds: ${occupiedCount}</h3>
    `;


    for (let i = 0; i < beds.length; i++) {

        let bed = beds[i];

       

        let bedDiv = document.createElement("div");
        bedDiv.classList.add("bed");

        if (bed.isOccupied) {
            bedDiv.classList.add("occupied");
            bedDiv.innerText = "Bed " + bed.bedNumber + "\nOccupied";
        } else {
            bedDiv.classList.add("available");
            bedDiv.innerText = "Bed " + bed.bedNumber + "\nAvailable";
        }

        bedDiv.onclick = function () {
            if (!bed.isOccupied) {
                bed.isOccupied = true;
                occupiedCount--;
            }
            bed.isOccupied = bed.isOccupied;
            renderBeds();
        };

        container.appendChild(bedDiv);
    }


}
renderBeds();
