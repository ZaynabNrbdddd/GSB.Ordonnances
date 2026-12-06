-- MISSION 3 : Sécurisation des mots de passe
-- Ce script documente la procédure. Les hash BCrypt doivent être générés
-- côté application (C#) car MySQL ne supporte pas BCrypt nativement.
--
-- Étape 1 : Vérifier l'état actuel (mots de passe en clair)
SELECT numMedecin, nom, prenom, motDePasse FROM MEDECIN;

-- Étape 2 : Après exécution de l'utilitaire C# HasherMotsDePasse(),
-- les mots de passe seront remplacés par des hash BCrypt du type :
-- $2a$11$xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
--
-- Exemple de mise à jour manuelle (hash généré par BCrypt.Net) :
-- UPDATE MEDECIN SET motDePasse = '$2a$11$...' WHERE numMedecin = 1;
