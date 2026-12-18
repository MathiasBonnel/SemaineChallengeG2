challenge_noel

USE `challenge_noel`;

atelier
INSERT INTO `utilisateur` (`utilisateur_login`, `utilisateur_mdp`, `role_id`, `atelier_id`) VALUES
	('pere.noel',          '22043D7FD250A00D58622D463EA727CB81A852A96669940F6F517EB73431364A', 3, NULL),
	('chef.atelier',       'FA0990AB6F2ECFD562611CEDAD67152E8C1117F91C22D15094D1E242314243AF', 2, 1),
	('lutin.construction', '0AA2DFEE6FB14774AB175DA7FE350A62ECAD1E10163BD8ABE7E28855194BEF85', 1, 2),
	('lutin.eveil',        '0AA2DFEE6FB14774AB175DA7FE350A62ECAD1E10163BD8ABE7E28855194BEF85', 1, 1);

UPDATE `materiel` SET `materiel_stock` = 500, `materiel_seuil_min` = 100;
UPDATE `materiel` SET `materiel_stock` = 80 WHERE `materiel_id` = 3;

INSERT INTO `parent` (`parent_nom`, `parent_prenom`, `parent_email`, `parent_mot_de_passe`) VALUES
	('Martin', 'Claire', 'claire.martin@example.com', 'mot-de-passe-de-test-non-utilisable');

INSERT INTO `enfant` (`enfant_prenom`, `enfant_nom`, `enfant_date_naissance`, `parent_id`) VALUES
	('Léo',  'Martin', '2019-03-14', 1),
	('Emma', 'Martin', '2016-08-02', 1);

INSERT INTO `lettre` (`lettre_annee`, `lettre_message`, `lettre_date_envoi`, `enfant_id`) VALUES
	(2026, 'Cher Père Noël, j''ai été très sage cette année. Je voudrais surtout des jouets pour construire et pour courir dehors.', '2026-12-01 10:00:00', 1),
	(2026, 'Cher Père Noël, cette année je rêve de jeux de réflexion et de poterie. Merci pour tout !', '2026-12-02 18:30:00', 2);

INSERT INTO `demande` (`demande_rang`, `lettre_id`, `jouet_id`) VALUES
	(1, 1, 6),
	(2, 1, 14),
	(3, 1, 26),
	(1, 2, 20),
	(2, 2, 22);
