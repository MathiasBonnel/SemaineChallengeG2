friche_ecommerce-- --------------------------------------------------------
-- Hôte:                         127.0.0.1
-- Version du serveur:           8.4.3 - MySQL Community Server - GPL
-- SE du serveur:                Win64
-- HeidiSQL Version:             12.8.0.6908
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Listage de la structure de la base pour challenge_noel
CREATE DATABASE IF NOT EXISTS `challenge_noel` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `challenge_noel`;

-- Listage de la structure de table challenge_noel. atelier
DROP TABLE IF EXISTS `atelier`;
CREATE TABLE IF NOT EXISTS `atelier` (
  `atelier_id` int NOT NULL AUTO_INCREMENT,
  `atelier_nom` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `categorie_id` int NOT NULL,
  PRIMARY KEY (`atelier_id`),
  KEY `fk_atelier_categorie` (`categorie_id`),
  CONSTRAINT `fk_atelier_categorie` FOREIGN KEY (`categorie_id`) REFERENCES `categorie` (`categorie_id`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.atelier : ~6 rows (environ)
INSERT INTO `atelier` (`atelier_id`, `atelier_nom`, `categorie_id`) VALUES
	(1, 'Atelier Éveil & Premiers Âges', 1),
	(2, 'Atelier Construction & Manipulation', 2),
	(3, 'Atelier Jeux d\'Imitation & Rôle', 3),
	(4, 'Atelier Jeux de Société & Réflexion', 4),
	(5, 'Atelier Créativité & Loisirs Créatifs', 5),
	(6, 'Atelier Plein Air & Motricité', 6);

-- Listage de la structure de table challenge_noel. categorie
DROP TABLE IF EXISTS `categorie`;
CREATE TABLE IF NOT EXISTS `categorie` (
  `categorie_id` int NOT NULL AUTO_INCREMENT,
  `categorie_libelle` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  PRIMARY KEY (`categorie_id`),
  UNIQUE KEY `categorie_libelle` (`categorie_libelle`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.categorie : ~6 rows (environ)
INSERT INTO `categorie` (`categorie_id`, `categorie_libelle`) VALUES
	(2, 'Construction & Manipulation'),
	(5, 'Créativité & Loisirs Créatifs'),
	(1, 'Éveil & Premiers Âges'),
	(3, 'Jeux d\'Imitation & Rôle'),
	(4, 'Jeux de Société & Réflexion'),
	(6, 'Plein Air & Motricité');

-- Listage de la structure de table challenge_noel. composer
DROP TABLE IF EXISTS `composer`;
CREATE TABLE IF NOT EXISTS `composer` (
  `jouet_id` int NOT NULL,
  `materiel_id` int NOT NULL,
  `quantite` int NOT NULL,
  PRIMARY KEY (`jouet_id`,`materiel_id`),
  KEY `fk_composer_materiel` (`materiel_id`),
  CONSTRAINT `fk_composer_jouet` FOREIGN KEY (`jouet_id`) REFERENCES `jouet` (`jouet_id`) ON DELETE CASCADE,
  CONSTRAINT `fk_composer_materiel` FOREIGN KEY (`materiel_id`) REFERENCES `materiel` (`materiel_id`),
  CONSTRAINT `chk_composer_quantite` CHECK ((`quantite` > 0))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.composer : ~94 rows (environ)
INSERT INTO `composer` (`jouet_id`, `materiel_id`, `quantite`) VALUES
	(1, 1, 15),
	(1, 2, 1),
	(1, 3, 1),
	(1, 5, 1),
	(2, 1, 22),
	(2, 2, 1),
	(2, 3, 1),
	(2, 4, 1),
	(3, 2, 1),
	(3, 5, 2),
	(4, 2, 4),
	(5, 1, 7),
	(5, 2, 1),
	(5, 3, 1),
	(5, 4, 1),
	(5, 5, 1),
	(6, 1, 26),
	(6, 4, 1),
	(7, 2, 12),
	(7, 3, 1),
	(8, 1, 19),
	(8, 2, 1),
	(8, 3, 1),
	(8, 4, 1),
	(9, 1, 14),
	(9, 2, 1),
	(9, 3, 1),
	(9, 4, 1),
	(10, 2, 20),
	(11, 1, 88),
	(11, 2, 4),
	(11, 3, 3),
	(11, 4, 2),
	(11, 5, 1),
	(12, 1, 5),
	(12, 2, 1),
	(12, 3, 1),
	(12, 4, 1),
	(12, 5, 3),
	(13, 1, 17),
	(13, 2, 2),
	(13, 3, 1),
	(13, 4, 1),
	(13, 5, 1),
	(14, 1, 4),
	(14, 2, 3),
	(14, 5, 5),
	(15, 1, 94),
	(15, 2, 2),
	(15, 3, 1),
	(15, 4, 3),
	(15, 5, 1),
	(16, 1, 5),
	(16, 2, 2),
	(16, 4, 1),
	(17, 2, 4),
	(18, 2, 2),
	(19, 1, 6),
	(19, 4, 1),
	(19, 5, 2),
	(20, 1, 10),
	(20, 3, 1),
	(20, 4, 1),
	(20, 5, 1),
	(21, 1, 8),
	(21, 2, 3),
	(21, 3, 1),
	(21, 4, 2),
	(22, 1, 1),
	(22, 2, 2),
	(22, 3, 1),
	(22, 4, 1),
	(23, 1, 4),
	(23, 2, 1),
	(23, 4, 1),
	(23, 5, 1),
	(24, 2, 5),
	(24, 3, 1),
	(25, 2, 3),
	(25, 5, 1),
	(26, 1, 29),
	(26, 2, 6),
	(26, 3, 3),
	(26, 4, 1),
	(26, 5, 1),
	(27, 2, 17),
	(27, 3, 15),
	(28, 2, 4),
	(28, 3, 1),
	(28, 5, 3),
	(29, 1, 34),
	(29, 4, 1),
	(30, 2, 1),
	(30, 5, 7);

-- Listage de la structure de table challenge_noel. demande
DROP TABLE IF EXISTS `demande`;
CREATE TABLE IF NOT EXISTS `demande` (
  `demande_id` int NOT NULL AUTO_INCREMENT,
  `demande_rang` int NOT NULL,
  `date_maj` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `lettre_id` int NOT NULL,
  `jouet_id` int NOT NULL,
  `etat_id` int NOT NULL DEFAULT '1',
  `utilisateur_id` int DEFAULT NULL,
  PRIMARY KEY (`demande_id`),
  UNIQUE KEY `uq_demande_rang` (`lettre_id`,`demande_rang`),
  UNIQUE KEY `uq_demande_jouet` (`lettre_id`,`jouet_id`),
  KEY `fk_demande_jouet` (`jouet_id`),
  KEY `fk_demande_etat` (`etat_id`),
  KEY `fk_demande_utilisateur` (`utilisateur_id`),
  CONSTRAINT `fk_demande_etat` FOREIGN KEY (`etat_id`) REFERENCES `etat` (`etat_id`),
  CONSTRAINT `fk_demande_jouet` FOREIGN KEY (`jouet_id`) REFERENCES `jouet` (`jouet_id`),
  CONSTRAINT `fk_demande_lettre` FOREIGN KEY (`lettre_id`) REFERENCES `lettre` (`lettre_id`) ON DELETE CASCADE,
  CONSTRAINT `fk_demande_utilisateur` FOREIGN KEY (`utilisateur_id`) REFERENCES `utilisateur` (`utilisateur_id`) ON DELETE SET NULL,
  CONSTRAINT `chk_demande_rang` CHECK ((`demande_rang` between 1 and 5))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.demande : ~0 rows (environ)

-- Listage de la structure de table challenge_noel. enfant
DROP TABLE IF EXISTS `enfant`;
CREATE TABLE IF NOT EXISTS `enfant` (
  `enfant_id` int NOT NULL AUTO_INCREMENT,
  `enfant_prenom` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `enfant_nom` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `enfant_date_naissance` date NOT NULL,
  `est_sage` tinyint(1) NOT NULL DEFAULT '1',
  `parent_id` int NOT NULL,
  PRIMARY KEY (`enfant_id`),
  KEY `fk_enfant_parent` (`parent_id`),
  CONSTRAINT `fk_enfant_parent` FOREIGN KEY (`parent_id`) REFERENCES `parent` (`parent_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.enfant : ~0 rows (environ)

-- Listage de la structure de table challenge_noel. etat
DROP TABLE IF EXISTS `etat`;
CREATE TABLE IF NOT EXISTS `etat` (
  `etat_id` int NOT NULL AUTO_INCREMENT,
  `etat_libelle` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `etat_ordre` int NOT NULL,
  PRIMARY KEY (`etat_id`),
  UNIQUE KEY `etat_libelle` (`etat_libelle`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.etat : ~8 rows (environ)
INSERT INTO `etat` (`etat_id`, `etat_libelle`, `etat_ordre`) VALUES
	(1, 'Lettre reçue', 1),
	(2, 'Validé par le Père Noël', 2),
	(3, 'En fabrication', 3),
	(4, 'Fabriqué', 4),
	(5, 'Emballé', 5),
	(6, 'Dans le traîneau', 6),
	(7, 'Distribué', 7),
	(8, 'Refusé par le Père Noël', 8);

-- Listage de la structure de table challenge_noel. jouet
DROP TABLE IF EXISTS `jouet`;
CREATE TABLE IF NOT EXISTS `jouet` (
  `jouet_id` int NOT NULL AUTO_INCREMENT,
  `jouet_nom` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `jouet_description` text CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci,
  `jouet_image` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `categorie_id` int NOT NULL,
  `tranche_id` int NOT NULL,
  PRIMARY KEY (`jouet_id`),
  KEY `fk_jouet_categorie` (`categorie_id`),
  KEY `fk_jouet_tranche` (`tranche_id`),
  CONSTRAINT `fk_jouet_categorie` FOREIGN KEY (`categorie_id`) REFERENCES `categorie` (`categorie_id`),
  CONSTRAINT `fk_jouet_tranche` FOREIGN KEY (`tranche_id`) REFERENCES `tranche_age` (`tranche_id`)
) ENGINE=InnoDB AUTO_INCREMENT=31 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.jouet : ~30 rows (environ)
INSERT INTO `jouet` (`jouet_id`, `jouet_nom`, `jouet_description`, `jouet_image`, `categorie_id`, `tranche_id`) VALUES
	(1, 'Arche d\'Éveil Sensorielle en Hêtre Massif', 'Conçue en bois de hêtre naturel non traité, cette arche stimule la vue et le toucher de bébé dès ses premiers mois. Ses trois suspensions amovibles en silicone alimentaire et coton bio encouragent la coordination œil-main. Stable et pliable, elle s\'installe facilement au-dessus d\'un tapis d\'éveil.', 'img/jouets/01-eveil-et-premiers-ages/01-arche-d-eveil-sensorielle-en-hetre-massif.jpg', 1, 1),
	(2, 'Cube d\'Activités Multisensoriel « Petit Renard »', 'Cinq faces de découvertes réunies dans un seul jouet : boulier, engrenages colorés, labyrinthe animalier et boîte à formes. Ce cube développe la motricité fine et la logique des tout-petits grâce à des peintures à l\'eau garanties sans substances toxiques.', 'img/jouets/01-eveil-et-premiers-ages/02-cube-d-activites-multisensoriel-petit-renard.jpg', 1, 2),
	(3, 'Livre en Tissu Bruissant « La Jungle Douce »', 'Avec ses pages en papier bruissant, son miroir incassable et ses textures variées (velours, feutrine, rubans), ce livre éveille la curiosité auditive et tactile. Lavable en machine, il dispose d\'un anneau d\'attache pratique pour la poussette ou le siège auto.', 'img/jouets/01-eveil-et-premiers-ages/03-livre-en-tissu-bruissant-la-jungle-douce.jpg', 1, 3),
	(4, 'Pyramide d\'Anneaux Arc-en-Ciel en Silicone', 'Sept anneaux souples aux teintes douces à empiler selon sa taille ou son imagination. Fabriqués en silicone de grade médical sans BPA, ils soulagent également les gencives lors des poussées dentaires et s\'emportent facilement dans le bain.', 'img/jouets/01-eveil-et-premiers-ages/04-pyramide-d-anneaux-arc-en-ciel-en-silicone.jpg', 1, 4),
	(5, 'Chien à Tirer Articulé en Bois', 'Ce compagnon sur roulettes suit les premiers pas de l\'enfant en remuant la queue et les oreilles grâce à son corps articulé. Ses roues équipées d\'un joint en caoutchouc assurent un déplacement silencieux et préservent les parquets de la maison.', 'img/jouets/01-eveil-et-premiers-ages/05-chien-a-tirer-articule-en-bois.jpg', 1, 5),
	(6, 'Baril de 100 Blocs de Construction en Bois Naturel et Coloré', 'Un grand classique indémodable comprenant 100 pièces géométriques (cylindres, ponts, cubes, triangles) pour bâtir des châteaux et des villes entières. Livré dans un seau de rangement avec couvercle trieur de formes intégré.', 'img/jouets/02-construction-et-manipulation/06-baril-de-100-blocs-de-construction-en-bois-naturel-et-c.jpg', 2, 6),
	(7, 'Coffret de 64 Tuiles Magnétiques Translucides', 'Ces plaques aimantées aux couleurs vitrail permettent de créer des structures en 2D et 3D spectaculaires, surtout devant une fenêtre ensoleillée. Les aimants sont sécurisés par soudure ultrasonique et rivets en acier pour une solidité maximale.', 'img/jouets/02-construction-et-manipulation/07-coffret-de-64-tuiles-magnetiques-translucides.jpg', 2, 7),
	(8, 'Circuit à Billes Modulable en Bois « Cascade » (60 pièces)', 'Rails rainurés, blocs percés, clochette d\'arrivée et 10 billes en verre pour concevoir des parcours à l\'infini. Ce jeu initie intuitivement les enfants aux lois de la gravité, de la vitesse et de la résolution de problèmes.', 'img/jouets/02-construction-et-manipulation/08-circuit-a-billes-modulable-en-bois-cascade-60-pieces.jpg', 2, 8),
	(9, 'Mallette d\'Établi et Outils à Visser (35 pièces)', 'Tournevis, clé plate, marteau, écrous et planches perforées permettent de monter des véhicules ou des robots selon les modèles fournis ou librement. L\'ensemble se replie dans une mallette en bois facile à transporter.', 'img/jouets/02-construction-et-manipulation/09-mallette-d-etabli-et-outils-a-visser-35-pieces.jpg', 2, 9),
	(10, 'Briques Souples Géantes « Maxi-Blocs » (40 pièces)', 'Légères, silencieuses et lavables, ces briques grand format s\'emboîtent sans effort par les petites mains pour construire des cabanes ou des murs à taille d\'enfant. Bords arrondis et plastique souple garanti sans phtalates.', 'img/jouets/02-construction-et-manipulation/10-briques-souples-geantes-maxi-blocs-40-pieces.jpg', 2, 10),
	(11, 'Cuisine Équipée en Bois « Petit Chef » avec Accessoires', 'Dotée de plaques à induction lumineuses et sonores, d\'un four, d\'un évier en inox et de 7 ustensiles, cette cuisine invite à reproduire les gestes des grands. Sa hauteur de plan de travail (50 cm) est parfaitement adaptée aux jeunes enfants.', 'img/jouets/03-jeux-d-imitation-et-role/11-cuisine-equipee-en-bois-petit-chef-avec-accessoires.jpg', 3, 11),
	(12, 'Mallette de Docteur en Bois et Tissu (12 accessoires)', 'Stéthoscope, thermomètre magnétique, seringue à ressort, tensiomètre et carnet de santé : tout le nécessaire pour soigner doudous et poupées tout en dédramatisant les visites médicales.', 'img/jouets/03-jeux-d-imitation-et-role/12-mallette-de-docteur-en-bois-et-tissu-12-accessoires.jpg', 3, 9),
	(13, 'Marchande et Caisse Enregistreuse en Bois', 'Équipée d\'un scanner, d\'un lecteur de carte bancaire, de pièces et billets factices ainsi que d\'un cageot de fruits et légumes à découper (attaches velcro). Idéal pour apprendre à compter en s\'amusant.', 'img/jouets/03-jeux-d-imitation-et-role/13-marchande-et-caisse-enregistreuse-en-bois.jpg', 3, 7),
	(14, 'Poupée Souple « Léa » et son Berceau en Osier', 'Une poupée au corps souple de 36 cm sentant délicatement la vanille, accompagnée de son couffin tressé, d\'un matelas et d\'une couverture en gaze de coton. Favorise l\'empathie et les jeux de soin au quotidien.', 'img/jouets/03-jeux-d-imitation-et-role/14-poupee-souple-lea-et-son-berceau-en-osier.jpg', 3, 6),
	(15, 'Maison de Poupées 3 Étages Meublée', 'Façade ouverte sur quatre pièces décorées avec soin (salon, cuisine, salle de bain, chambre) et livrée avec 15 meubles en bois massif. Sa structure robuste en bois certifié FSC garantit des années d\'histoires inventées.', 'img/jouets/03-jeux-d-imitation-et-role/15-maison-de-poupees-3-etages-meublee.jpg', 3, 7),
	(16, 'Jeu Coopératif « Le Verger des Écureuils »', 'Tous ensemble contre l\'hiver ! Les joueurs lancent le dé couleur et coopèrent pour récolter les noisettes en bois avant que la feuille d\'automne ne tombe. Des règles simples, des parties rapides (15 min) et zéro frustration.', 'img/jouets/04-jeux-de-societe-et-reflexion/16-jeu-cooperatif-le-verger-des-ecureuils.jpg', 4, 9),
	(17, 'Jeu de Logique Évolutif « Défi Pingouins » (60 défis)', 'Un casse-tête individuel où il faut placer les blocs de banquise autour des pingouins sans les bloquer. Avec 4 niveaux de difficulté progressifs et un format compact à couvercle, c\'est le compagnon idéal des voyages en train ou voiture.', 'img/jouets/04-jeux-de-societe-et-reflexion/17-jeu-de-logique-evolutif-defi-pingouins-60-defis.jpg', 4, 12),
	(18, 'Jeu d\'Observation et Rapidité « Bataille des Monstres »', 'Soyez le plus rapide à repérer le monstre possédant le bon nombre d\'yeux, de cornes et la bonne couleur ! Un jeu de cartes illustré avec humour qui aiguise l\'attention visuelle et les réflexes en famille.', 'img/jouets/04-jeux-de-societe-et-reflexion/18-jeu-d-observation-et-rapidite-bataille-des-monstres.jpg', 4, 13),
	(19, 'Jeu de Mémoire Tactile « Devine dans le Sac »', 'Plongez la main dans le sac en coton et reconnaissez au toucher la figurine en bois correspondant à la carte tirée, sans regarder. Développe le sens tactile, le vocabulaire descriptif et la concentration.', 'img/jouets/04-jeux-de-societe-et-reflexion/19-jeu-de-memoire-tactile-devine-dans-le-sac.jpg', 4, 11),
	(20, 'Coffret Échecs et Dames Magnétiques « Junior »', 'Un plateau pliant en bois équipé de pièces aimantées et d\'un livret pédagogique illustré pour apprendre les déplacements pas à pas. Parfait pour initier les jeunes stratèges à la réflexion et à l\'anticipation.', 'img/jouets/04-jeux-de-societe-et-reflexion/20-coffret-echecs-et-dames-magnetiques-junior.jpg', 4, 12),
	(21, 'Mallette d\'Artiste Complète 85 Pièces en Bois', 'Crayons de couleur, pastels à l\'huile, feutres lavables, pastilles d\'aquarelle et pinceaux rangés dans un coffret en bois compartimenté. Tout est à portée de main pour dessiner, peindre et expérimenter les techniques.', 'img/jouets/05-creativite-et-loisirs-creatifs/21-mallette-d-artiste-complete-85-pieces-en-bois.jpg', 5, 14),
	(22, 'Atelier de Poterie sans Cuisson « Mes Premiers Bols »', 'Comprend 1 kg d\'argile autodurcissante à l\'air libre, des outils de modelage en bois, 6 pots de peinture acrylique et un vernis brillant. Les créations sèchent en 24 heures sans passage au four.', 'img/jouets/05-creativite-et-loisirs-creatifs/22-atelier-de-poterie-sans-cuisson-mes-premiers-bols.jpg', 5, 12),
	(23, 'Coffret Perles en Bois à Enfiler « Animaux de la Forêt »', '45 grosses perles en bois peint et 4 lacets à embouts rigides pour créer des colliers et bracelets facilement. Un atelier calme qui renforce la patience et la précision des mouvements.', 'img/jouets/05-creativite-et-loisirs-creatifs/23-coffret-perles-en-bois-a-enfiler-animaux-de-la-foret.jpg', 5, 9),
	(24, 'Tablette Graphique Lumineuse à Décalquer A4', 'Ultra-fine et dotée de 3 niveaux de luminosité LED anti-scintillement, cette tablette permet de reproduire facilement les planches modèles incluses (dinosaures, véhicules, animaux) et d\'apprendre les proportions du dessin.', 'img/jouets/05-creativite-et-loisirs-creatifs/24-tablette-graphique-lumineuse-a-decalquer-a4.jpg', 5, 13),
	(25, 'Kit de Fabrication de Bougies en Cire d\'Abeille', 'Une activité manuelle 100 % naturelle et sans chaleur : il suffit de rouler les feuilles de cire d\'abeille gaufrées et colorées autour des mèches en coton pour créer jusqu\'à 8 bougies parfumées au miel.', 'img/jouets/05-creativite-et-loisirs-creatifs/25-kit-de-fabrication-de-bougies-en-cire-d-abeille.jpg', 5, 12),
	(26, 'Draisienne Évolutive en Bois Sans Pédales', 'Idéale pour acquérir l\'équilibre naturel avant le passage au vélo sans petites roues. Sa selle rembourrée réglable en hauteur (32 à 42 cm) et ses pneus gonflables tout-terrain assurent confort et stabilité sur tous les chemins.', 'img/jouets/06-plein-air-et-motricite/26-draisienne-evolutive-en-bois-sans-pedales.jpg', 6, 15),
	(27, 'Trottinette 3 Roues Pliable à Roues Lumineuses', 'Grâce à son système de direction par transfert de poids, l\'enfant tourne intuitivement en toute sécurité. Le guidon s\'ajuste sur 4 hauteurs et les roues LED s\'illuminent automatiquement par dynamo dès que ça roule, sans piles.', 'img/jouets/06-plein-air-et-motricite/27-trottinette-3-roues-pliable-a-roues-lumineuses.jpg', 6, 7),
	(28, 'Kit d\'Explorateur Nature « Petit Aventurier »', 'Jumelles antichocs grossissement 4x, boussole, loupe d\'observation, boîte à insectes aérée et filet à papillons télescopique réunis dans un sac à dos léger. Tout pour observer la faune et la flore en forêt ou au jardin.', 'img/jouets/06-plein-air-et-motricite/28-kit-d-explorateur-nature-petit-aventurier.jpg', 6, 14),
	(29, 'Jeu de Quilles Finlandaises en Bois Numérotées', '12 quilles en pin massif numérotées de 1 à 12 et un lanceur livrés dans une caisse de transport en bois. Un jeu d\'adresse convivial pour le jardin, le parc ou la plage qui fait travailler le calcul mental à chaque lancer.', 'img/jouets/06-plein-air-et-motricite/29-jeu-de-quilles-finlandaises-en-bois-numerotees.jpg', 6, 16),
	(30, 'Parachute Coopératif Arc-en-Ciel (3 mètres)', 'Toile en nylon indéchirable équipée de 8 poignées renforcées pour faire rebondir des balles en équipe ou créer des vagues géantes. Parfait pour les anniversaires, l\'école ou les après-midis au parc.', 'img/jouets/06-plein-air-et-motricite/30-parachute-cooperatif-arc-en-ciel-3-metres.jpg', 6, 17);

-- Listage de la structure de table challenge_noel. lettre
DROP TABLE IF EXISTS `lettre`;
CREATE TABLE IF NOT EXISTS `lettre` (
  `lettre_id` int NOT NULL AUTO_INCREMENT,
  `lettre_annee` year NOT NULL,
  `lettre_message` text CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci,
  `lettre_date_envoi` datetime DEFAULT NULL,
  `enfant_id` int NOT NULL,
  PRIMARY KEY (`lettre_id`),
  UNIQUE KEY `uq_lettre_enfant_annee` (`enfant_id`,`lettre_annee`),
  CONSTRAINT `fk_lettre_enfant` FOREIGN KEY (`enfant_id`) REFERENCES `enfant` (`enfant_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.lettre : ~0 rows (environ)

-- Listage de la structure de table challenge_noel. materiel
DROP TABLE IF EXISTS `materiel`;
CREATE TABLE IF NOT EXISTS `materiel` (
  `materiel_id` int NOT NULL AUTO_INCREMENT,
  `materiel_nom` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `materiel_stock` int NOT NULL DEFAULT '0',
  `materiel_unite` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `materiel_seuil_min` int NOT NULL DEFAULT '0',
  PRIMARY KEY (`materiel_id`),
  UNIQUE KEY `materiel_nom` (`materiel_nom`),
  CONSTRAINT `chk_materiel_stock` CHECK ((`materiel_stock` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.materiel : ~0 rows (environ)
INSERT INTO `materiel` (`materiel_id`, `materiel_nom`, `materiel_stock`, `materiel_unite`, `materiel_seuil_min`) VALUES
	(1, 'Bois', 0, 'unité (100 g)', 0),
	(2, 'Plastique', 0, 'unité (100 g)', 0),
	(3, 'Métal', 0, 'unité (100 g)', 0),
	(4, 'Peinture', 0, 'unité (100 g)', 0),
	(5, 'Tissus', 0, 'unité (100 g)', 0);

-- Listage de la structure de table challenge_noel. parent
DROP TABLE IF EXISTS `parent`;
CREATE TABLE IF NOT EXISTS `parent` (
  `parent_id` int NOT NULL AUTO_INCREMENT,
  `parent_nom` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `parent_prenom` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `parent_email` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `parent_mot_de_passe` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `parent_telephone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `parent_adresse_livraison` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `parent_complement_adresse` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `parent_code_postal` varchar(10) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `parent_ville` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `parent_pays` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `token_reset` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `token_expiration` datetime DEFAULT NULL,
  PRIMARY KEY (`parent_id`),
  UNIQUE KEY `parent_email` (`parent_email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.parent : ~0 rows (environ)

-- Listage de la structure de table challenge_noel. role
DROP TABLE IF EXISTS `role`;
CREATE TABLE IF NOT EXISTS `role` (
  `role_id` int NOT NULL AUTO_INCREMENT,
  `role_libelle` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  PRIMARY KEY (`role_id`),
  UNIQUE KEY `role_libelle` (`role_libelle`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.role : ~0 rows (environ)
INSERT INTO `role` (`role_id`, `role_libelle`) VALUES
	(2, 'Chef d\'atelier'),
	(1, 'Lutin fabricant'),
	(3, 'Père Noël');

-- Listage de la structure de table challenge_noel. tranche_age
DROP TABLE IF EXISTS `tranche_age`;
CREATE TABLE IF NOT EXISTS `tranche_age` (
  `tranche_id` int NOT NULL AUTO_INCREMENT,
  `tranche_libelle` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `age_min` int NOT NULL,
  `age_max` int NOT NULL,
  PRIMARY KEY (`tranche_id`),
  CONSTRAINT `chk_tranche_ages` CHECK (((`age_min` >= 0) and (`age_min` <= `age_max`)))
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.tranche_age : ~0 rows (environ)
INSERT INTO `tranche_age` (`tranche_id`, `tranche_libelle`, `age_min`, `age_max`) VALUES
	(1, '0 - 12 mois', 0, 12),
	(2, '12 - 24 mois', 12, 24),
	(3, '0 - 18 mois', 0, 18),
	(4, '6 - 24 mois', 6, 24),
	(5, '12 - 36 mois', 12, 36),
	(6, '2 - 6 ans', 24, 72),
	(7, '3 - 8 ans', 36, 96),
	(8, '4 - 9 ans', 48, 108),
	(9, '3 - 6 ans', 36, 72),
	(10, '18 mois - 5 ans', 18, 60),
	(11, '3 - 7 ans', 36, 84),
	(12, '6 - 12 ans', 72, 144),
	(13, '5 - 10 ans', 60, 120),
	(14, '4 - 10 ans', 48, 120),
	(15, '2 - 5 ans', 24, 60),
	(16, '5 - 12 ans', 60, 144),
	(17, '3 - 10 ans', 36, 120);

-- Listage de la structure de table challenge_noel. utilisateur
DROP TABLE IF EXISTS `utilisateur`;
CREATE TABLE IF NOT EXISTS `utilisateur` (
  `utilisateur_id` int NOT NULL AUTO_INCREMENT,
  `utilisateur_login` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `utilisateur_mdp` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `role_id` int NOT NULL,
  `atelier_id` int DEFAULT NULL,
  PRIMARY KEY (`utilisateur_id`),
  UNIQUE KEY `utilisateur_login` (`utilisateur_login`),
  KEY `fk_utilisateur_role` (`role_id`),
  KEY `fk_utilisateur_atelier` (`atelier_id`),
  CONSTRAINT `fk_utilisateur_atelier` FOREIGN KEY (`atelier_id`) REFERENCES `atelier` (`atelier_id`) ON DELETE SET NULL,
  CONSTRAINT `fk_utilisateur_role` FOREIGN KEY (`role_id`) REFERENCES `role` (`role_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Listage des données de la table challenge_noel.utilisateur : ~0 rows (environ)

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
