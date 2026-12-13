﻿using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Spt.Tables;
using WTTServerCommonLib.Helpers;


namespace EukEcoSPC9pack.Helpers
{
    [Injectable]
    public class EcoQuestHelper(TemplateTable templateTable, ISptLogger<EcoQuestHelper> logger, QuestHelper questHelper)
    {

        // Define weapon IDs
        // ReSharper disable InconsistentNaming
        // ReSharper disable IdentifierTypo
        //snipers
        
        //smg
        private const string SPC9 = "6b1b2a614c9cf1a468f93ec7";
        
        
        public void ModifyQuests()
        {
            var quests = templateTable.Quests;
            

            // Tickets, Please (64e7b9a4aac4cd0a726562cb)
            questHelper.AddWeaponsToKillCondition(quests, "64e7b9a4aac4cd0a726562cb", [
                SPC9
            ]);

        }
    }
}
