-- MISSION 1 : Composition multi-molécules des médicaments

CREATE TABLE IF NOT EXISTS MOLECULE (
    codeMolecule INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS COMPOSER (
    codeMedicament INT,
    codeMolecule INT,
    PRIMARY KEY (codeMedicament, codeMolecule),
    FOREIGN KEY (codeMedicament) REFERENCES MEDICAMENT(codeMedicament),
    FOREIGN KEY (codeMolecule) REFERENCES MOLECULE(codeMolecule)
);

-- Données de test
INSERT INTO MOLECULE (nom) VALUES
('Paracétamol'),
('Ibuprofène'),
('Codéine'),
('Amoxicilline'),
('Acide clavulanique');

-- Exemples d'associations (à adapter selon les codeMedicament existants)
-- INSERT INTO COMPOSER (codeMedicament, codeMolecule) VALUES (1, 1);
-- INSERT INTO COMPOSER (codeMedicament, codeMolecule) VALUES (1, 3);
-- INSERT INTO COMPOSER (codeMedicament, codeMolecule) VALUES (2, 4);
-- INSERT INTO COMPOSER (codeMedicament, codeMolecule) VALUES (2, 5);
