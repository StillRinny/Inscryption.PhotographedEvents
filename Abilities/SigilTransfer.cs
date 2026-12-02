using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DiskCardGame;
using InscryptionAPI.Card;
using InscryptionAPI.Helpers;
using Sirenix.Utilities;

namespace PhotographedEvents.Abilities
{
    public class SigilTransfer : AbilityBehaviour {
        public static Ability ability;
        public override Ability Ability => ability;

        public static void AddAbility() {
            AbilityInfo abil = AbilityManager.New(PluginInfo.ABILITY_GUID,
                rulebookName: "Sigil Transfer",
                rulebookDescription: "When a card bearing this sigil attacks another creature and it perishes, " +
                                     "the victim's sigils are added to a random friendly creature other than the sigil bearer.",
                behavior: typeof(SigilTransfer),
                pathToArt: "SigilTransfer.png"
            );
            abil.SetPixelAbilityIcon(TextureHelper.GetImageAsTexture("SigilTransfer_a2.png"));
            abil.AddMetaCategories(AbilityMetaCategory.Part1Rulebook);
            abil.powerLevel = 8;
            abil.canStack = false;
            abil.opponentUsable = false;
            ability = abil.ability;
        }

        private const string ID = "*st.ab:";
        
        public override bool RespondsToOtherCardDie(PlayableCard deadCard, CardSlot _, bool fromCombat, PlayableCard killer) =>
            fromCombat && killer == Card; // DeadCard was killed in combat by BaseCard
        public override IEnumerator OnOtherCardDie(PlayableCard deadCard, CardSlot _, bool fromCombat, PlayableCard killer) {
            List<CardSlot> slots = Singleton<BoardManager>.Instance.GetSlots(killer.IsPlayerCard()).Where(s => s.Card != null && s.Card != killer && s.Card.IsPlayerCard()).ToList();
            if (slots.IsNullOrEmpty()) { // No other cards on the owner side
                killer.Anim.StrongNegationEffect();
                yield break;
            }
            
            PlayableCard alliedCard = slots[SeededRandom.Range(0, slots.Count, GetRandomSeed())].Card; // Get random Allied Card 
            CardModificationInfo mod = alliedCard.TemporaryMods.Find(m => 
                m.singletonId != null && m.singletonId == ID); // Find CardMod by ID | It's needed to optimize game when BaseCard kills many Cards
            if (mod == null) { // No CardMod found -> create a new and add it to Allied Card
                mod = new CardModificationInfo { singletonId = ID, fromCardMerge = true };
                alliedCard.TemporaryMods.Add(mod); // There is no abilities for now, so, we don't need to add it using AddTemporaryMod() function
            }
            
            List<Ability> deadCardAbilities = deadCard.AllAbilities(); // Get all abilities from DeadCard
            mod.abilities.AddRange(deadCardAbilities); // Add abilities to the CardMod
            foreach (var abil in deadCardAbilities) { // Attach abilityBehaviors to new abilities only
                alliedCard.TriggerHandler.AddAbility(abil);
            }
            
            alliedCard.Anim.LightNegationEffect();
            // start of Attaching temp red emission
            Type type = CustomType.GetType("DiskCardGame", nameof(RedEmission));
            if (!alliedCard.gameObject.GetComponent(type))
                (alliedCard.gameObject.AddComponent(type) as CardAppearanceBehaviour).ApplyAppearance();
            // end of Attaching temp red emission 
            alliedCard.OnStatsChanged(); // Rerender Card
        }
    }
}