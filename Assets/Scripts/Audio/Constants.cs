using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Constants
{
    public static class Constants
    {
        public enum SFXType
        {
            GunShoot,
            Jetpack,
            Blast,
            Grab,
            Shoot,
            Hurt,
            CollectObject,
            AstaroidCollision
        }

        public enum BGMType
        {
            Menu,
            Training,
            Gameplay,
            Battle
        }

        public enum UISFXType
        {
            ButtonClick,
            PopUpToggle,
            IAPComplete
        }

    }
}