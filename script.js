document.getElementById("regForm").addEventListener("submit", function(e){
    let pass = document.getElementsByName("password")[0].value;
    let cpass = document.getElementsByName("confirm_password")[0].value;

    if(pass !== cpass){
        alert("Passwords do not match!");
        e.preventDefault();
    }
});
