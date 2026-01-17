using System.Linq;
using MSCLoader;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace RespectMySoberiety
{
    public class RespectMySoberiety : Mod
    {
        public override string ID => "RespectMySobriety"; //Your mod ID (unique)
        public override string Name => "Respect My Sobriety!"; //You mod name
        public override string Author => "Krutonium"; //Your Username
        public override string Version => "1.0"; //Version
        public override string Description => "Force Jokke to Respect your Sobriety - And your Wallet!"; //Short description of your mod
        public override Game SupportedGames => Game.MyWinterCar; //Supported Games

        public override void ModSetup()
        {
            SetupFunction(Setup.OnLoad, Mod_OnLoad);
            SetupFunction(Setup.FixedUpdate, Mod_FairDealing);
            SetupFunction(Setup.ModSettings, Mod_Settings);
        }

        private void Mod_FairDealing()
        {
            if (fairDealing.GetValue())
            {
                valueSubtract.Value = 0f;
                KiljuValueNew.Value = KiljuValue.Value;
            }
        }

        private SettingsCheckBox noDrink;
        private SettingsCheckBox fairDealing;
        private void Mod_Settings()
        {
            noDrink = Settings.AddCheckBox("noDrink", "Disable being forced to Drink", false);
            fairDealing = Settings.AddCheckBox("fairDealing", "Disable Price Reduction", false);
            Settings.AddText(
                "About Price Reduction: Every time you sell Jokke a Bottle of Alcohol, he will reduce the amount he's willing to pay you by 10mk, until he's paying you a measly 10mk per bottle, max. This disables that behaviour.");
            Settings.AddButton("Apply", onClick:Update);
        }

        private void Update()
        {
            if (fairDealing.GetValue())
            {
                PlayMakerExtensions.GetPlayMakerState(gameObject, "Pay on 3").Actions[2].Enabled = false;
                PlayMakerExtensions.GetPlayMakerState(gameObject, "Pay on 3").Actions[3].Enabled = false;
                PlayMakerExtensions.GetPlayMakerState(gameObject, "Pay on 3").Actions[4].Enabled = false;
            }
            else
            {
                PlayMakerExtensions.GetPlayMakerState(gameObject, "Pay on 3").Actions[2].Enabled = true;
                PlayMakerExtensions.GetPlayMakerState(gameObject, "Pay on 3").Actions[3].Enabled = true;
                PlayMakerExtensions.GetPlayMakerState(gameObject, "Pay on 3").Actions[4].Enabled = true;
            }
            if (noDrink.GetValue())
            {
                PlayMakerExtensions.GetPlayMakerState(gameObject, "Freeze Can").Actions[1].Enabled = false;
            }
        }
        
        private FsmFloat valueSubtract;
        private FsmFloat KiljuValue;
        private FsmFloat KiljuValueNew;
        private GameObject gameObject;
        private void Mod_OnLoad()
        {
            gameObject = Resources.FindObjectsOfTypeAll<GameObject>()
                .First((GameObject x) => x.name == "CanTrigger");
            if (gameObject == null)
            {
                Debug.Log("[Respect My Sobriety!] canTrigger not found.");
                return;
            }
            //PlayMakerExtensions.GetPlayMakerState(gameObject, "Freeze Can").Actions[1].Expect<IntAdd>().Enabled = false;
            valueSubtract = gameObject.GetComponent<PlayMakerFSM>().FsmVariables.FindFsmFloat("ValueSubtract");
            KiljuValue = gameObject.GetComponent<PlayMakerFSM>().FsmVariables.FindFsmFloat("KiljuValue");
            KiljuValueNew = gameObject.GetComponent<PlayMakerFSM>().FsmVariables.FindFsmFloat("KiljuValueNew");
            Update();
        }
    }
}