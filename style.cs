* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

body {
    background: linear-gradient(135deg, #4e54c8, #8f94fb);
    font-family: "Poppins", sans-serif;
    height: 100vh;
    display: flex;
    justify-content: center;
    align-items: center;
}

.container {
    width: 400px;
    background: #ffffffdd;
    backdrop-filter: blur(8px);
    padding: 30px;
    border-radius: 12px;
    box-shadow: 0 8px 25px rgba(0,0,0,0.2);
    animation: fadeIn 0.7s ease-in-out;
}

@keyframes fadeIn {
    from { opacity: 0; transform: translateY(30px); }
    to { opacity: 1; transform: translateY(0); }
}

h2 {
    text-align: center;
    margin-bottom: 20px;
    color: #333;
    font-size: 26px;
    font-weight: 600;
}

label {
    font-weight: 500;
    color: #222;
}

input {
    width: 100%;
    padding: 10px;
    margin-top: 6px;
    margin-bottom: 14px;
    border: 2px solid transparent;
    border-radius: 6px;
    background: #f1f1f1;
    font-size: 15px;
    transition: .3s;
}

input:focus {
    border-color: #6a5af9;
    background: #fff;
    box-shadow: 0 0 8px rgba(106, 90, 249, 0.5);
    outline: none;
}

button {
    width: 100%;
    background: #6a5af9;
    color: #fff;
    padding: 12px;
    font-size: 17px;
    border: none;
    border-radius: 6px;
    cursor: pointer;
    transition: 0.3s;
}

button:hover {
    background: #5947ff;
    transform: scale(1.03);
}

.error {
    color: #ff2c2c;
    font-size: 14px;
    margin-top: -8px;
    margin-bottom: 10px;
    display: block;
}

.success {
    color: #0dcf47;
    text-align: center;
    font-size: 16px;
    font-weight: bold;
    margin-top: 12px;
}
