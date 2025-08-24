<?php

//acces à la db
    $servername = "localhost";  // mettre l'adresse du serveur en ligne si en ligne
    $username = "root";
    $password = "";
    $dbname = "navalbase";

//variables envoyées par l'utilisateur
//$loginUser = $_POST["loginUser"];
//$loginPass = $_POST["loginPass"];

$loginUser = 'Kevin';
$loginPass = 'Mot_De_Passe_Kev';


// créer la connexion
$conn = new mysqli($servername, $username, $password, $dbname);

// verifier connexion a la db
if ($conn->connect_error) {
    die("Connection failed: ". $conn->connect_error);

}

$sql = "SELECT password FROM usertest WHERE username = '" . $loginUser . "'";
$result = $conn->query($sql);

if ($result->num_rows > 0) {
  // comparer couple mdp user
  while($row = $result->fetch_assoc()) {
    if($row["password"] == $loginPass)
    {
        echo "Login Success ";
        //on peut maintenant avoir les données user
    }

    else
    {
        echo "Login failed";
    }
  }
} else {
  echo "User not exists";
}
$conn->close();


?>