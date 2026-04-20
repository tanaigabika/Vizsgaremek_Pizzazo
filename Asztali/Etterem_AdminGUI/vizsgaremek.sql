-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Ápr 20. 01:49
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `vizsgaremek`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `asztalfoglalas`
--

CREATE TABLE `asztalfoglalas` (
  `foglalas_id` int(11) NOT NULL,
  `fo_menny` int(11) NOT NULL,
  `mikor` datetime NOT NULL,
  `felhasznalok_user_id` int(11) NOT NULL,
  `telefonszam` varchar(30) DEFAULT NULL,
  `megjegyzes` varchar(500) DEFAULT NULL,
  `elfogadasi_statusz` tinyint(1) NOT NULL DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `asztalfoglalas`
--

INSERT INTO `asztalfoglalas` (`foglalas_id`, `fo_menny`, `mikor`, `felhasznalok_user_id`, `telefonszam`, `megjegyzes`, `elfogadasi_statusz`) VALUES
(6, 2, '2026-04-24 15:00:00', 2, NULL, NULL, 0),
(7, 2, '2026-04-19 23:00:00', 2, NULL, NULL, 0);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `fizetesmod`
--

CREATE TABLE `fizetesmod` (
  `fizetesmod_id` int(11) NOT NULL,
  `megnevezes` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `fizetesmod`
--

INSERT INTO `fizetesmod` (`fizetesmod_id`, `megnevezes`) VALUES
(1, 'Készpénz'),
(2, 'Bankkártya');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `meretek`
--

CREATE TABLE `meretek` (
  `meret_id` int(11) NOT NULL,
  `meret_nev` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `meretek`
--

INSERT INTO `meretek` (`meret_id`, `meret_nev`) VALUES
(1, '25 cm'),
(2, '32 cm'),
(3, '45 cm');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `pizzak`
--

CREATE TABLE `pizzak` (
  `pizza_id` int(11) NOT NULL,
  `pizza_neve` varchar(100) NOT NULL,
  `leiras` text DEFAULT NULL,
  `ar` int(11) DEFAULT NULL,
  `termek_tipus` varchar(50) DEFAULT 'pizza'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `pizzak`
--

INSERT INTO `pizzak` (`pizza_id`, `pizza_neve`, `leiras`, `ar`, `termek_tipus`) VALUES
(1, 'Klasszikus', 'A Klasszikus Pizza minden idők egyik legkedveltebb változata, amely a hagyományos olasz pizzák ízvilágát hozza el az étkezésekhez. A ropogós, vékony tészta alapja a friss paradicsomszósz, amelynek enyhén savanykás, édes íze tökéletesen harmonizál a mozzarella sajt olvadó, krémes állagával. A friss, vékonyra szeletelt szalámi vagy sonka és a fűszerek, mint az oregánó és bazsalikom, az autentikus ízélményt garantálják. Minden falatban érezhető a hagyomány és a minőségi alapanyagok találkozása, amely egyszerre laktató és ízletes élményt nyújt.', NULL, 'pizza'),
(2, 'Itáliai', 'Az Itáliai Pizza egy klasszikus olasz étel, amely vékony, ropogós tésztájával és friss alapanyagaival hódít. A paradicsomszósz és mozzarella sajt harmonikus kombinációja, valamint a friss bazsalikom vagy szalámi adja a pizza jellegzetes, autentikus ízét. Az egyszerű, mégis gazdag ízvilág tökéletesen tükrözi az olasz konyha tisztaságát és frissességét. Az étel elkészítése nagy odafigyelést igényel, hiszen a minőségi alapanyagok és a megfelelő sütési technika kulcsfontosságú.', NULL, 'pizza'),
(3, 'Fitness', 'A Fitness Pizza egy könnyed, egészséges alternatíva a hagyományos pizzákhoz, amit a tápanyagban gazdag alapanyagok és a kalóriaszegény választások jellemeznek. A vékony, teljes kiőrlésű tészta gazdag rostokban, a paradicsomszósz friss zöldségekből készült, és a sajt helyett gyakran valamilyen alacsony zsírtartalmú, fehérjében gazdag alternatívát használnak. Tetején sovány húsok, mint csirkemell vagy pulyka, valamint friss zöldségek, mint spenót, paprika, cukkini és gomba kerülnek, melyek vitaminokban és ásványi anyagokban gazdagok.', NULL, 'pizza'),
(4, 'Aphrodité', 'Az Aphrodité pizza egy különleges, ínycsiklandó kreáció, amely nevét a szerelem és szépség görög istennőjéről kapta – és méltó is hozzá. Ez a pizza nem csupán egy étel, hanem egy igazi gasztronómiai élmény, amely az érzékekrehat. Alapját egy lágy, krémes tejfölös vagy klasszikus paradicsomos szósz adja, amit fokhagymával, bazsalikommal és oregánóval fűszereznek, hogy már az első falatnál elvarázsolja a kóstolót. Az ízek harmóniáját a friss, omlós mozzarella és a selymesen olvadó sajtok tökéletes egyensúlya teremti meg. A tetejére helyezett zamatos sonka vagy könnyű tengeri finomságok még különlegesebbé teszik ezt a fogást. A pizzát koronázó lédús paradicsomkarikák és friss zöldfűszerek üde, mediterrán hangulatot kölcsönöznek neki.', NULL, 'pizza'),
(5, 'Bugaci májas', 'A bugaci májas pizza egy magyaros ízvilágú különlegesség, amely a fűszeres májasköről kapta a nevét. Az alapja általában tejföl vagy paradicsomszósz, erre kerül a füsthölt bugaci májas, hagyma és paprika. Gyakran szórják meg erősebb karakteru sájttal, például füsthölt sájttal, hogy kiemeljék az ízeket. Ez a pizza kiváló választás a hagyományos, laktátó feltéteket kedvelőknek.', NULL, 'pizza'),
(6, 'Csirkés taco', 'A csirkés taco pizza egy izgalmas fúziós étel, amely ötvözi a mexikói taco ízvilágát az olasz pizza alapjaival. A pizzatésztára fűszeres, pirított csirkemell, kukorica, bab, jalapeño és sajt kerül, majd sütés után friss salátával, paradicsommal és tejföllel díszítik. Az étel egyszerre ropogós, szaftos és pikáns, igazi különlegesség a megszokott ízekhez képest. A fűszerezésben a római kömény, a chili és a fokhagyma dominál, amelyek még karakteresebbé teszik a feltétet. A frissen ráhalmozott zöldségek üdítő kontrasztot adnak a forró, olvadt sajtnak és a fűszeres húsnak. Minden falatban egyszerre jelenik meg a taco jellegzetes frissessége és a pizza házias lágysága.', NULL, 'pizza'),
(7, 'Fokhagymás tejfölös', 'A fokhagymás tejfölös csirkés pizza a magyar ízvilágnak is tökéletesen megfelel. Az alapja fokhagymával ízesített tejföl, erre kerül a fűszeresen sült csirkemell, lilahagyma, paprika és reszelt sajt. Sütés után a pizza kívül ropogós, belül szaftos marad, a fokhagyma pedig karakteres aromát ad minden falatnak. A zöldségek frissessége szépen ellensúlyozza a tejföl krémességét és a csirke szaftosságát. A sajt olvadós rétege összefogja az ízeket, így a pizza minden része harmonikusan simul egymáshoz. Az étel egyszerre laktató és könnyed, ezért akár hétköznapi vacsorának, akár vendégváró fogásnak is ideális.', NULL, 'pizza'),
(8, 'Son-Go-Ku', 'A Son-Go-Ku pizza valószínűleg egy különleges, játékos nevű pizza, ami intenzív, energikus ízvilágot sugall. Tipikusan fűszeres csirke, friss zöldségek és olvadó sajt kombinációjával készül, hogy minden falat robbanásszerűen ízletes legyen.A ropogós tészta és a gazdag feltétek együtt olyan erőt adnak az ízeknek, mintha egy igazi „szuper harcos” lakomáját ennéd. Tökéletes választás azoknak, akik szeretik a karakteres, lendületes pizzákat, amelyek minden falatban új energiát adnak.', NULL, 'pizza'),
(9, 'Hawaii', 'A Hawaii pizza sonkával, olvadó sajttal és édes ananásszal készül, amely különleges egyensúlyt teremt az édes és sós ízek között. Megosztó, mégis ikonikus választás azoknak, akik szeretik a merész párosításokat.A ropogós tésztán elterülő paradicsomszósz tökéletes alapot ad a gazdag feltéteknek. A szaftos sonka és a lédús ananász találkozása minden falatban izgalmas ízélményt nyújt. Az olvadó sajt krémessége finoman összeköti az édes és sós elemeket. Könnyed, mégis karakteres választás, amely kitűnik a klasszikus pizzák közül. Ideális azok számára, akik szeretnek új ízeket felfedezni és nem riadnak vissza a szokatlan kombinációktól.', NULL, 'pizza'),
(10, 'Magyaros', 'A Magyaros pizza gazdag, fűszeres feltétekkel készül, gyakran kolbásszal, sonkával és paprikával, hogy a hagyományos magyar ízeket hozza el minden falatban. Laktató és karakteres választás a hazai ízek kedvelőinek. A ropogós, aranybarnára sült tészta tökéletes alapot biztosít a bőséges feltéteknek. A fűszeres kolbász és a zamatos sonka harmonikusan egészíti ki egymást. A friss paprika és hagyma még intenzívebbé teszi az ízeket, igazi magyaros karaktert adva a pizzának. A gazdag paradicsomszósz és az olvadó sajt krémesen fogja össze az összetevőket. Tartalmas, kiadós fogás, amely egyetlen szelettel is jól lakat. Ideális választás azoknak, akik szeretik a markáns, hagyományos ízvilágot.', NULL, 'pizza'),
(11, 'Pepperoni', 'A Pepperoni pizza gazdag, fűszeres pepperoni szeletekkel és olvadó sajttal készül, ami minden falatban karakteres, enyhén csípős ízt ad. Klasszikus, húsos pizza, amely a pepperoni rajongóinak igazi kedvence. Ropogós, vékony vagy vastag tésztán egyaránt tökéletes választás, a pepperoni pedig sütés közben enyhén megpirul, így még intenzívebb ízt kap. Az olvadt sajt és a fűszeres feltét kombinációja igazán laktató élményt nyújt, ezért ideális egy gyors ebédhez vagy egy baráti összejövetelhez is. Ha szereted a karakteres, kissé csípős ízeket, ez a pizza biztosan nem fog csalódást okozni.', NULL, 'pizza'),
(12, 'Kívánság pizza', 'A Kívánság pizza pontosan azt nyújtja, amit szeretnél: te válogatod össze a feltéteket, így minden falat a saját ízlésedre van szabva. Friss alapanyagokból, ropogós tésztával készül, hogy tökéletes legyen az élmény. Legyen szó húsos, zöldséges vagy extrán sajtos verzióról, itt bármi megvalósítható. Egyedi, laktató és mindig olyan, amilyennek megálmodod. Minden pizza frissen, rendelésre készül, így garantált a minőség és az ízek harmóniája, és tökéletes választás, ha nem akarsz kompromisszumot kötni.', NULL, 'pizza'),
(13, 'Tiramisu', 'A tiramisu egy krémes, olasz desszert, amely lágy mascarpone krémből, babapiskótából, és kakaóporból készül.', 1490, 'desszert'),
(14, 'Panna Cotta', 'A panna cotta egy selymes, olasz desszert, amely tejszínből és vaníliából készül, lágy, rezgős állaggal.', 1290, 'desszert'),
(15, 'Gelato - 1 gombóc', 'Krémes olasz fagylalt többféle ízben.', 490, 'desszert'),
(16, 'Házi limonádé', 'A klasszikus limonádé egyszerű, mégis frissítő ital.', 890, 'udito'),
(17, 'Házi málnás limonádé', 'A házi málnás limonádé frissítő és gyümölcsös ital.', 990, 'udito'),
(18, 'Cola', 'Szénsavas üdítőital.', 690, 'udito');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `pizzak_meretek`
--

CREATE TABLE `pizzak_meretek` (
  `pizza_meret_id` int(11) NOT NULL,
  `pizza_id` int(11) NOT NULL,
  `meret_id` int(11) NOT NULL,
  `ar` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `pizzak_meretek`
--

INSERT INTO `pizzak_meretek` (`pizza_meret_id`, `pizza_id`, `meret_id`, `ar`) VALUES
(1, 1, 1, 2990),
(2, 1, 2, 3490),
(3, 1, 3, 4590),
(4, 2, 1, 2990),
(5, 2, 2, 3490),
(6, 2, 3, 4590),
(7, 3, 1, 2990),
(8, 3, 2, 3490),
(9, 3, 3, 4590),
(10, 4, 1, 2990),
(11, 4, 2, 3490),
(12, 4, 3, 4590),
(13, 5, 1, 2990),
(14, 5, 2, 3490),
(15, 5, 3, 4590),
(16, 6, 1, 2990),
(17, 6, 2, 3490),
(18, 6, 3, 4590),
(19, 7, 1, 2990),
(20, 7, 2, 3490),
(21, 7, 3, 4490),
(22, 8, 1, 2990),
(23, 8, 2, 3490),
(24, 8, 3, 4490),
(25, 9, 1, 2990),
(26, 9, 2, 3490),
(27, 9, 3, 4490),
(28, 10, 1, 2990),
(29, 10, 2, 3490),
(30, 10, 3, 4490),
(31, 11, 1, 2990),
(32, 11, 2, 3490),
(33, 11, 3, 4490),
(34, 12, 1, 2990),
(35, 12, 2, 3490),
(36, 12, 3, 4490);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `rendelesek`
--

CREATE TABLE `rendelesek` (
  `rendeles_id` int(11) NOT NULL,
  `felhasznalok_user_id` int(11) NOT NULL,
  `fizetesmod_id` int(11) NOT NULL,
  `rendeles_ido` datetime NOT NULL,
  `fizetendo_osszeg` int(11) NOT NULL,
  `teljesites` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `rendelesek`
--

INSERT INTO `rendelesek` (`rendeles_id`, `felhasznalok_user_id`, `fizetesmod_id`, `rendeles_ido`, `fizetendo_osszeg`, `teljesites`) VALUES
(1, 2, 1, '2026-04-12 15:17:32', 690, NULL),
(2, 2, 2, '2026-04-15 16:40:44', 5540, NULL),
(4, 2, 1, '2026-04-19 18:52:56', 9140, NULL),
(7, 2, 1, '2026-04-19 22:57:50', 5160, NULL),
(8, 4, 2, '2026-04-19 21:10:19', 5490, NULL),
(9, 4, 1, '2026-04-20 00:07:26', 3490, NULL);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `rendelesi_tetelek`
--

CREATE TABLE `rendelesi_tetelek` (
  `rendelesi_tetel_id` int(11) NOT NULL,
  `rendeles_id` int(11) NOT NULL,
  `termek_id` int(11) DEFAULT NULL,
  `meret_id` int(11) DEFAULT NULL,
  `extra_feltet` varchar(500) DEFAULT NULL,
  `mennyiseg` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `rendelesi_tetelek`
--

INSERT INTO `rendelesi_tetelek` (`rendelesi_tetel_id`, `rendeles_id`, `termek_id`, `meret_id`, `extra_feltet`, `mennyiseg`) VALUES
(1, 1, 18, NULL, '{\"tipus\":\"udito\",\"id\":17,\"nev\":\"Cola\"}', 1),
(2, 2, 3, 3, '{\"extras\":[\"Kukorica\",\"Gomba\",\"Jalap\\u00e9\\u00f1o\",\"Sonka\"]}', 1),
(6, 4, 2, 2, '{\"extras\":[\"Sajt\",\"Jalap\\u00e9\\u00f1o\",\"Sonka\"]}', 1),
(7, 4, 16, NULL, '{\"tipus\":\"udito\",\"id\":15,\"nev\":\"H\\u00e1zi limon\\u00e1d\\u00e9\"}', 1),
(8, 4, 18, NULL, '{\"tipus\":\"udito\",\"id\":17,\"nev\":\"Cola\"}', 1),
(9, 4, 13, NULL, '{\"tipus\":\"desszert\",\"id\":12,\"nev\":\"Tiramisu\"}', 1),
(10, 4, 14, NULL, '{\"tipus\":\"desszert\",\"id\":13,\"nev\":\"Panna Cotta\"}', 1),
(11, 4, 15, NULL, '{\"tipus\":\"desszert\",\"id\":14,\"nev\":\"Gelato - 1 gomb\\u00f3c\"}', 1),
(18, 7, 18, NULL, '{\"tipus\":\"udito\",\"id\":18,\"nev\":\"Cola\"}', 1),
(19, 7, 15, NULL, '{\"tipus\":\"desszert\",\"id\":15,\"nev\":\"Gelato - 1 gombóc\"}', 2),
(20, 7, 5, 2, '{\"tipus\":\"pizza\",\"id\":5,\"nev\":\"Bugaci májas\"}', 1),
(21, 8, 12, 3, '{\"extras\":[\"Kukorica\",\"Gomba\",\"Csirke\",\"Pepperoni\",\"Bacon\"]}', 1),
(22, 9, 12, 2, '{\"tipus\":\"pizza\",\"id\":12,\"nev\":\"Kívánság pizza\",\"meret\":\"32 cm\",\"extras\":{\"alap\":[\"Kukorica\",\"Gomba\"],\"premium\":[\"Csirke\"]}}', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `szallitas`
--

CREATE TABLE `szallitas` (
  `szallitas_id` int(11) NOT NULL,
  `szallitasi_cim` varchar(150) NOT NULL,
  `megjegyzes` varchar(255) DEFAULT NULL,
  `rendeles_id` int(11) NOT NULL,
  `felhasznalok_user_id` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `szallitas`
--

INSERT INTO `szallitas` (`szallitas_id`, `szallitasi_cim`, `megjegyzes`, `rendeles_id`, `felhasznalok_user_id`) VALUES
(2, 'wfasf3w', NULL, 2, 2),
(4, 'Madarász Viktor 43, 3, 3', NULL, 4, 2),
(7, 'peldautca 12', 'hadja az ajtoban', 7, 2),
(8, 'tesztutca123', NULL, 8, 4),
(9, 'nemfontosutca12', '', 9, 4);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `user`
--

CREATE TABLE `user` (
  `user_id` int(11) NOT NULL,
  `nev` varchar(100) NOT NULL,
  `email` varchar(100) NOT NULL,
  `telefonszam` varchar(20) DEFAULT NULL,
  `password` varchar(255) NOT NULL,
  `created_at` datetime DEFAULT NULL,
  `updated_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `user`
--

INSERT INTO `user` (`user_id`, `nev`, `email`, `telefonszam`, `password`, `created_at`, `updated_at`) VALUES
(2, 'Turai Flóra', 'turai.flora@verebelyszki.hu', NULL, '$2y$12$0IjGCVz57Di6hJBhshcYj.n3JQ6k9aOxm21rqAj6Y5z3j2Y7HKpVq', '2026-04-12 14:57:06', '2026-04-19 18:53:44'),
(4, 'Szőcs Máté', 'szcsmate1@gmail.com', '06702431824', '$2y$12$Jw4rTgbWl4xzQNMgTH8fWOv59pnixvwRHMb/NaqhISUM9YCLTtAta', '2026-04-19 21:06:00', '2026-04-19 21:06:00');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `asztalfoglalas`
--
ALTER TABLE `asztalfoglalas`
  ADD PRIMARY KEY (`foglalas_id`),
  ADD KEY `fk_foglalas_user` (`felhasznalok_user_id`);

--
-- A tábla indexei `fizetesmod`
--
ALTER TABLE `fizetesmod`
  ADD PRIMARY KEY (`fizetesmod_id`);

--
-- A tábla indexei `meretek`
--
ALTER TABLE `meretek`
  ADD PRIMARY KEY (`meret_id`),
  ADD UNIQUE KEY `uq_meret_nev` (`meret_nev`);

--
-- A tábla indexei `pizzak`
--
ALTER TABLE `pizzak`
  ADD PRIMARY KEY (`pizza_id`),
  ADD UNIQUE KEY `uq_termek_neve` (`pizza_neve`);

--
-- A tábla indexei `pizzak_meretek`
--
ALTER TABLE `pizzak_meretek`
  ADD PRIMARY KEY (`pizza_meret_id`),
  ADD UNIQUE KEY `uq_termek_meret` (`pizza_id`,`meret_id`),
  ADD KEY `fk_termek_meretek_meret` (`meret_id`);

--
-- A tábla indexei `rendelesek`
--
ALTER TABLE `rendelesek`
  ADD PRIMARY KEY (`rendeles_id`),
  ADD KEY `fk_rendeles_fizetesmod` (`fizetesmod_id`),
  ADD KEY `fk_rendeles_user` (`felhasznalok_user_id`);

--
-- A tábla indexei `rendelesi_tetelek`
--
ALTER TABLE `rendelesi_tetelek`
  ADD PRIMARY KEY (`rendelesi_tetel_id`),
  ADD KEY `fk_tetel_termek` (`termek_id`),
  ADD KEY `fk_tetel_meret` (`meret_id`),
  ADD KEY `fk_tetel_rendeles` (`rendeles_id`);

--
-- A tábla indexei `szallitas`
--
ALTER TABLE `szallitas`
  ADD PRIMARY KEY (`szallitas_id`),
  ADD UNIQUE KEY `uq_szallitas_rendeles` (`rendeles_id`),
  ADD KEY `fk_szallitas_user` (`felhasznalok_user_id`);

--
-- A tábla indexei `user`
--
ALTER TABLE `user`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `email_cim` (`email`),
  ADD UNIQUE KEY `uq_telefonszam` (`telefonszam`);

--
-- A kiírt táblák AUTO_INCREMENT értéke
--

--
-- AUTO_INCREMENT a táblához `asztalfoglalas`
--
ALTER TABLE `asztalfoglalas`
  MODIFY `foglalas_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT a táblához `fizetesmod`
--
ALTER TABLE `fizetesmod`
  MODIFY `fizetesmod_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT a táblához `meretek`
--
ALTER TABLE `meretek`
  MODIFY `meret_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT a táblához `pizzak`
--
ALTER TABLE `pizzak`
  MODIFY `pizza_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;

--
-- AUTO_INCREMENT a táblához `pizzak_meretek`
--
ALTER TABLE `pizzak_meretek`
  MODIFY `pizza_meret_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=37;

--
-- AUTO_INCREMENT a táblához `rendelesek`
--
ALTER TABLE `rendelesek`
  MODIFY `rendeles_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT a táblához `rendelesi_tetelek`
--
ALTER TABLE `rendelesi_tetelek`
  MODIFY `rendelesi_tetel_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- AUTO_INCREMENT a táblához `szallitas`
--
ALTER TABLE `szallitas`
  MODIFY `szallitas_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT a táblához `user`
--
ALTER TABLE `user`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `asztalfoglalas`
--
ALTER TABLE `asztalfoglalas`
  ADD CONSTRAINT `fk_foglalas_user` FOREIGN KEY (`felhasznalok_user_id`) REFERENCES `user` (`user_id`) ON UPDATE CASCADE;

--
-- Megkötések a táblához `pizzak_meretek`
--
ALTER TABLE `pizzak_meretek`
  ADD CONSTRAINT `fk_termek_meretek_meret` FOREIGN KEY (`meret_id`) REFERENCES `meretek` (`meret_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_termek_meretek_termek` FOREIGN KEY (`pizza_id`) REFERENCES `pizzak` (`pizza_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `rendelesek`
--
ALTER TABLE `rendelesek`
  ADD CONSTRAINT `fk_rendeles_fizetesmod` FOREIGN KEY (`fizetesmod_id`) REFERENCES `fizetesmod` (`fizetesmod_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_rendeles_user` FOREIGN KEY (`felhasznalok_user_id`) REFERENCES `user` (`user_id`) ON UPDATE CASCADE;

--
-- Megkötések a táblához `rendelesi_tetelek`
--
ALTER TABLE `rendelesi_tetelek`
  ADD CONSTRAINT `fk_tetel_meret` FOREIGN KEY (`meret_id`) REFERENCES `meretek` (`meret_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_tetel_rendeles` FOREIGN KEY (`rendeles_id`) REFERENCES `rendelesek` (`rendeles_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_tetel_termek` FOREIGN KEY (`termek_id`) REFERENCES `pizzak` (`pizza_id`) ON UPDATE CASCADE;

--
-- Megkötések a táblához `szallitas`
--
ALTER TABLE `szallitas`
  ADD CONSTRAINT `fk_szallitas_rendeles` FOREIGN KEY (`rendeles_id`) REFERENCES `rendelesek` (`rendeles_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_szallitas_user` FOREIGN KEY (`felhasznalok_user_id`) REFERENCES `user` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
