using System;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    public class Kitchen : Interactable
    {
        [SerializeField] private Sprite gaiaPortrait;

        public override void Interact(PlayerInteractor interactor)
        {
            bool canTea = Manager.Quests.CanBrewTea;
            bool canRemedy = Manager.Endings.CanBrewRemedy();

            if (!canTea && !canRemedy)
            {
                Think("The old cooking pot. Nothing to cook right now.");
                return;
            }

            List<string> choices = new List<string>();
            List<Action> actions = new List<Action>();

            if (canTea)
            {
                choices.Add("Brew herbal tea");
                actions.Add(Manager.Quests.BrewTea);
            }

            if (canRemedy)
            {
                choices.Add("Brew the remedy");
                actions.Add(() => Manager.Endings.Trigger(EndingType.Selfish));
            }

            choices.Add("Not now");
            actions.Add(null);

            GameEvents.RaiseDialogueRequested(new DialogueRequest
            {
                Speaker = "Gaia",
                Portrait = gaiaPortrait,
                Lines = canRemedy
                    ? new[] { "I have the Sunpetal and the Tidebloom with me...", "Together they could make Mom's remedy." }
                    : new[] { "The old cooking pot. What should I brew?" },
                Choices = choices.ToArray(),
                OnChoice = choice =>
                {
                    if (choice >= 0 && choice < actions.Count)
                        actions[choice]?.Invoke();
                }
            });
        }
    }
}
