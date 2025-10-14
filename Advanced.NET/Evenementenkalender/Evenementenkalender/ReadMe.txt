Oefening 2: Een Evenementenkalender




Laten we een eenvoudige evenementenkalender maken die evenementen kan toevoegen en 
verwijderen, en waarbij abonnees op de hoogte worden gebracht wanneer evenementen worden 
toegevoegd of verwijderd. We zullen delegates en events gebruiken om dit te realiseren. 

------------------------------------------------------------------------------------------------------------------

1. Maak een klasse genaamd Evenement met de volgende eigenschappen: 
• string Naam (de naam van het evenement) 
• DateTime Datum (de datum van het evenement) 

------------------------------------------------------------------------------------------------------------------

2. Creëer een klasse genaamd EvenementenKalender met de volgende functionaliteit: 
• Een delegate genaamd EvenementToegevoegdHandler met een void returntype en 
een Evenement parameter. 
• Een delegate genaamd EvenementVerwijderdHandler met een void returntype en 
een Evenement parameter. 
• Twee events genaamd EvenementToegevoegd en EvenementVerwijderd met behulp 
van de respectieve delegates. Deze events worden geactiveerd wanneer een 
evenement wordt toegevoegd of verwijderd. 
• Een lijst (bijvoorbeeld een List<Evenement>) om de evenementen bij te houden. 

------------------------------------------------------------------------------------------------------------------

3. Implementeer volgende methods in de EvenementenKalender klasse om evenementen toe 
te voegen en te verwijderen: 
• Een methode VoegEvenementToe die een Evenement als parameter accepteert en 
het evenement toevoegt aan de lijst. Deze methode moet ook het 
EvenementToegevoegd event activeren. 
• Een methode VerwijderEvenement die een Evenement als parameter accepteert en 
het evenement uit de lijst verwijdert. Deze methode moet het 
EvenementVerwijderd event activeren.

------------------------------------------------------------------------------------------------------------------

4. Maak een klasse genaamd EvenementenLogger die abonneert op de EvenementToegevoegd 
en EvenementVerwijderd events van de EvenementenKalender. Wanneer een evenement 
wordt toegevoegd of verwijderd, toon je een bericht op de console met de naam en datum 
van het evenement. 

------------------------------------------------------------------------------------------------------------------

5. In de Main methode van je programma: 
• Maak een instantie van de EvenementenKalender. 
• Maak een instantie van de EvenementenLogger 
• Voeg enkele evenementen toe aan de kalender en verwijder er een paar. 