namespace NarrativeGame
{
    internal class Story
    {
        public static void PlayStory(Dialog current)
        {
            string history = "";
            while (current != null)
            {
                current.DisplayLine();
                history += $"{current.Speaker.Name}: {current.Line}\n";
                while (Console.ReadKey(true).Key != ConsoleKey.F) {}

                if (current.Choices != null && current.Choices.Length > 0 && (current.RequiredMenuChoice == null || current.RequiredMenuChoice.Selected))
                {
                    int selected = 0;
                    selected = MenuUtility.ScrollMenu(current.Choices, history);
                    current.Choices[selected].Selected = true;
                    current = current.Choices[selected].NextLine;
                    Console.Clear();
                    history = "";
                }
                else
                {
                    current = current.NextLine;
                }
            }
        }

        public static Dialog BuildStory(string name)
        {
            Character player = new Character(name);
            Character npcRaven = new Character("Raven");
            Character npcElena = new Character("Elena");
            Character npcAdam = new Character("Adam");
            Character narrator = new Character("Narratore");
            Character npcBartender = new Character("Barista");
            Character npcCorporate = new Character("Responsabile");
            Character npcRadio = new Character("Radio");
            Character papers = new Character("Foglio");

            Dialog dialog = new Dialog();

            dialog.AddLine(npcRadio, "Gooood morning, Night City! Un'altra splendida giornata nella capitale delle opportunità! Sempre che tu abbia abbastanza eddies per permettertele. Oggi partiamo con una notizia bomba...");
            dialog.AddLine(narrator, "Ti trovi in un piccolo bar di Watson insieme alla tua socia Raven. Una donna sulla cinquantina si avvicina al vostro tavolo.");
            dialog.AddLine(npcElena, "Siete voi i mercenari?");
            dialog.AddLine(player, "Dipende da quanto paghi.");
            dialog.AddLine(npcElena, "Mio figlio è scomparso tre giorni fa. La polizia non vuole aiutarmi.");
            dialog.AddLine(npcRaven, "Sai che novità.");
            dialog.AddLine(npcElena, "Ho soltanto 2.000 eurodollari. Vi prego.");
            dialog.AddLine(narrator, "Normalmente, per 2.000 eurodollari non avresti nemmeno portato fuori la spazzatura a una povera vecchietta. Eppure, c'è qualcosa negli occhi di quella donna che ti ricorda tua madre.");
            dialog.AddLine(player, "Va bene.");
            dialog.AddLine(npcRaven, "Cos-?!");
            dialog.AddLine(narrator, "La donna sorride e appoggia una fotografia sul tavolo.");
            dialog.AddLine(player, "Da dove possiamo iniziare?");
            dialog.AddLine(npcElena, "Il suo appartamento. Oppure il locale dove lavorava.");
            dialog.AddLine(npcRaven, $"Duemila eddies? Sul serio, {player.Name}?");
            dialog.AddLine(player, "Hai problemi?");
            dialog.AddLine(npcRaven, "Sì, generalmente li chiamo bollette.");
            dialog.AddLine(player, "Andiamo, Raven.");
            dialog.AddLine(npcRaven, "Un giorno la tua generosità ci ammazzerà.");
            Dialog finalDialog = dialog.AddLine(narrator, "Con una fotografia, due indirizzi e un compenso decisamente misero, hai appena accettato il tuo prossimo incarico.");

            /* Investigate the apartment */

            Dialog apartmentDialog = new Dialog();
            apartmentDialog.AddLine(narrator, "Benvenuto negli appartamenti popolari di Watson! Pochi metri quadrati, pareti sottili e un affitto esagerato. Il sogno di ogni cittadino modello.\nL'appartamento di Adam è completamente vuoto, fatta eccezione per alcuni mobili e un terminale.");
            apartmentDialog.AddLine(npcRaven, "Nessun segno di lotta. Sembra che abbia traslocato.");
            apartmentDialog.AddLine(narrator, "Accendendo il terminale, trovi diverse fatture mediche intestate a Elena. Trovi anche una ricevuta di pagamento emessa da una società chiamata NeuroLife.");
            apartmentDialog.AddLine(player, "Qualcuno gli ha versato 80.000 eddies.");
            apartmentDialog.AddLine(npcRaven, "Per quella cifra sparirei anch'io");
            Dialog endApartmentDialog = apartmentDialog.AddLine(narrator, "Tra i documenti trovi l'indirizzo della società.");

            /* Question his colleagues. */

            Dialog colleaguesDialog = new Dialog();
            colleaguesDialog.AddLine(narrator, "Musica assordante, alcol sintetico e clienti poco raccomandabili. Il locale dove lavorava Adam rappresenta perfettamente la vita notturna di Watson.");
            colleaguesDialog.AddLine(player, "Cerchiamo un certo Adam. Lavorava qui.");
            colleaguesDialog.AddLine(npcBartender, "Si è licenziato. Ha trovato qualcosa di meglio.");
            colleaguesDialog.AddLine(npcRaven, "Che genere di lavoro?");
            colleaguesDialog.AddLine(npcBartender, "Non lo so. Continuava a ripetere che finalmente avrebbe potuto aiutare sua madre. Diceva che non vedeva l'ora di vederla sorridere di nuovo.");
            colleaguesDialog.AddLine(narrator, "Il barista recupera una brochure che Adam aveva lasciato dietro il bancone.");
            colleaguesDialog.AddLine(papers, "NeuroLife – Trasforma il tuo passato in un futuro migliore.");
            Dialog endColleaguesDialog = colleaguesDialog.AddLine(npcRaven, "Odio le pubblicità delle corporazioni.");

            finalDialog.Choices = new Choice[2];
            Choice apartmentChoice = finalDialog.AddChoice("Indagare nell'appartamento.", apartmentDialog.NextLine);
            Choice colleagueChoice = finalDialog.AddChoice("Interrogare i suoi colleghi.", colleaguesDialog.NextLine);

            Dialog neuroLifeDialog = new Dialog();
            neuroLifeDialog.AddLine(player, "Direi che abbiamo una pista.");

            endApartmentDialog.NextLine = neuroLifeDialog.NextLine;
            endColleaguesDialog.NextLine = neuroLifeDialog.NextLine;

            neuroLifeDialog.AddLine(npcRaven, "Andiamo alla NeuroLife.");
            neuroLifeDialog.AddLine(narrator, "Pavimenti immacolati, aria condizionata e dipendenti sorridenti. Benvenuto nel meraviglioso mondo delle corporazioni!\nNeuroLife si occupa di acquistare ricordi umani per utilizzarli nell'intrattenimento, nella pubblicità e nelle esperienze virtuali.\nDietro una parete di vetro riconosci il ragazzo della fotografia.");
            neuroLifeDialog.AddLine(player, "Adam?");
            neuroLifeDialog.AddLine(npcAdam, "Ci conosciamo?");
            neuroLifeDialog.AddLine(player, "Ci manda tua madre.");
            neuroLifeDialog.AddLine(npcAdam, "Mia madre?");
            neuroLifeDialog.AddLine(narrator, "Il ragazzo ti guarda confuso. Non sembra riconoscere nemmeno la donna nella fotografia.");
            finalDialog = neuroLifeDialog.AddLine(npcRaven, "Choom... qui c'è qualcosa che non va.");

            /* Demand explanations from the corporation. */
            Dialog corporateDialog = new Dialog();
            corporateDialog.AddLine(narrator, "Un responsabile della NeuroLife ti accoglie nel suo ufficio e ti mostra un contratto.");
            corporateDialog.AddLine(npcCorporate, "Il signor Adam ha volontariamente ceduto i propri ricordi autobiografici in cambio di un compenso.");
            corporateDialog.AddLine(player, "Restituiteglieli.");
            corporateDialog.AddLine(npcCorporate, "Impossibile. L'estrazione è irreversibile.");
            corporateDialog.AddLine(npcRaven, "Avete comprato la sua intera vita.");
            corporateDialog.AddLine(npcCorporate, "Preferiamo definirlo uno scambio commerciale.");
            Dialog endCorporateDialog = corporateDialog.AddLine(narrator, "Sul contratto è indicata anche la destinazione del pagamento: una clinica specializzata nella cura della malattia di Elena.\nOgni documento è firmato. Ogni procedura è autorizzata.\nChe splendida giornata per gli affari!");

            /* Ask for an explanation regarding the compensation. */
            Dialog paymentDialog = new Dialog();
            paymentDialog.AddLine(player, "Quindi tutti i suoi ricordi valevano soltanto 80.000 eddies?");
            paymentDialog.AddLine(npcCorporate, "Il valore dei ricordi varia in base alla loro qualità e al loro potenziale commerciale. Il signor Adam ha ricevuto un'offerta più che ragionevole.");
            paymentDialog.AddLine(npcRaven, "E quanto vale il ricordo di tua madre?");
            paymentDialog.AddLine(npcCorporate, "Non vedo come questa domanda sia pertinente.");
            paymentDialog.AddLine(npcRaven, "Già, immaginavo.");
            Dialog endPaymentDialog = paymentDialog.AddLine(narrator, "Il responsabile chiude il contratto e ti augura una buona giornata. Dopotutto, per lui sei soltanto un'altra persona che gli sta facendo perdere tempo.");

            /* Speak directly with Adam. */
            Dialog adamDialog = new Dialog();
            adamDialog.AddLine(narrator, "Ti siedi accanto ad Adam e gli mostri la fotografia.");
            adamDialog.AddLine(player, "Questa donna si chiama Elena. È tua madre.");
            adamDialog.AddLine(npcAdam, "Mi dispiace. Non ricordo nulla.");
            adamDialog.AddLine(npcRaven, "Perché hai accettato di vendere i tuoi ricordi?");
            adamDialog.AddLine(npcAdam, "Non ricordo nemmeno quello.");
            adamDialog.AddLine(narrator, "Adam estrae dalla tasca un foglio scritto a mano, lasciato a se stesso prima dell'operazione.");
            adamDialog.AddLine(papers, "Se stai leggendo questo messaggio, significa che ha funzionato. Non cercare di recuperare ciò che hai perso. Ne valeva la pena.");
            Dialog endAdamDialog = adamDialog.AddLine(npcRaven, "Cazzo...");

            /* Tell Adam what you discovered. */
            Dialog discoveredDialog = new Dialog();
            discoveredDialog.AddLine(player, "Il tuo collega mi ha detto che prima di andartene volevi soltanto vedere tua madre sorridere.");
            discoveredDialog.AddLine(npcAdam, "Com'era?");
            discoveredDialog.AddLine(player, "Cosa?");
            discoveredDialog.AddLine(npcAdam, "Il suo sorriso.");
            discoveredDialog.AddLine(narrator, "Adam ti osserva, aspettando una risposta.");
            discoveredDialog.AddLine(player, "Potresti chiederglielo di persona.");
            discoveredDialog.AddLine(npcAdam, "Dici che sarebbe felice di vedermi?");
            Dialog endDiscoverdDialog = discoveredDialog.AddLine(npcRaven, "Sì, Adam. Credo proprio di sì.");

            finalDialog.Choices = new Choice[2];
            finalDialog.AddChoice("Pretendere spiegazioni dalla corporazione.", corporateDialog.NextLine);
            finalDialog.AddChoice("Parlare direttamente con Adam.", adamDialog.NextLine);

            Dialog homeDialog = new Dialog();
            homeDialog.AddLine(narrator, "Convincere Adam a incontrare Elena non è particolarmente difficile. Dopotutto, per lui si tratta soltanto di conoscere una persona nuova.\nElena apre la porta di casa.");
            endDiscoverdDialog.NextLine = homeDialog.NextLine;
            endPaymentDialog.NextLine = homeDialog.NextLine;
            
            homeDialog.AddLine(npcElena, "Adam!");
            homeDialog.AddLine(narrator, "La donna abbraccia suo figlio, che rimane immobile.");
            homeDialog.AddLine(npcElena, "Avevo paura di averti perso.");
            homeDialog.AddLine(npcAdam, "Mi dispiace, signora. Lei chi è?");
            homeDialog.AddLine(narrator, "La donna rimane in silenzio.\nRaven appoggia la fotografia sul tavolo e si dirige verso l'uscita.");
            homeDialog.AddLine(npcRaven, "Andiamo, choom. Abbiamo finito.");
            homeDialog.AddLine(narrator, "Mentre cammini per le strade di Watson, un enorme schermo pubblicitario attira la tua attenzione." +
                "\nUna pubblicità della NeuroLife mostra alcuni ricordi familiari acquistati dalla società." +
                "\nRiconosci una donna e un bambino che festeggiano un compleanno." +
                "\nElena e Adam." +
                "\nNeuroLife. Perché i ricordi più belli meritano di vivere per sempre.");

            endCorporateDialog.Choices = new Choice[2];
            endCorporateDialog.AddChoice("[80.000 eddies] Chiedi spiegazioni sul compenso.", paymentDialog.NextLine);
            endCorporateDialog.AddChoice("Termina la conversazione.", homeDialog.NextLine);
            endCorporateDialog.RequiredMenuChoice = apartmentChoice;
            endCorporateDialog.NextLine = homeDialog.NextLine;

            endAdamDialog.Choices = new Choice[2];
            endAdamDialog.AddChoice("[Il sorriso della madre] Racconta ad Adam ciò che hai scoperto.", discoveredDialog.NextLine);
            endAdamDialog.AddChoice("Termina la conversazione.", homeDialog.NextLine);
            endAdamDialog.RequiredMenuChoice = colleagueChoice;
            endAdamDialog.NextLine = homeDialog.NextLine;

            return dialog;
        }
    }
}
