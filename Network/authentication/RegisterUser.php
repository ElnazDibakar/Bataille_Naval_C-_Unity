<?php

//acces à la db
    $servername = "localhost";  // mettre l'adresse du serveur en ligne si en ligne
    $username = "root";
    $password = "";
    $dbname = "navalbase";

//variables envoyées par l'utilisateur
//$loginUser = $_POST["loginUser"];
//$loginPass = $_POST["loginPass"];

$loginUser = 'Kevin2';
$loginPass = 'Mot_De_Passe_Kev2';


// créer la connexion
$conn = new mysqli($servername, $username, $password, $dbname);

// verifier connexion a la db
if ($conn->connect_error) {
    die("Connection failed: ". $conn->connect_error);

}

$sql = "SELECT username FROM usertest WHERE username = '" . $loginUser . "'";
$result = $conn->query($sql);

if ($result->num_rows > 0)
{
    //alert user this username already taken
    echo "Username is already taken";
  
}
else
{
  echo "Creating user ...";
  //  insert user and password into database
  $sql2 = "INSERT INTO usertest (username, password) VALUES ('" . $loginUser . "', '" . $loginPass . "')";

  if ($conn->query($sql2) === TRUE) {
    echo "New user created successfully";
  } else {
    echo "Error: " . $sql2 . "<br>" . $conn->error;
  }

}
$conn->close();


?>