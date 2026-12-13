using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SailwindRigBalance.Compat
{
    /// <summary>
    /// Keeps Breathing Lateens' force from sea out of a shipyard reading.
    ///
    /// Breathing Lateens (FluffyJesus/Breathing-lateens, checked against v1.0.2) replaces the
    /// lateen force in a postfix on Sail.UpdateWindForceOnSail, the method the model drives for
    /// every pose. The postfix computes nothing itself: it copies figures that the sail's
    /// LateenTrimState works out in LateUpdate from the live sail and the live wind, among them
    /// a force direction held in world space. That LateUpdate solve returns before computing any
    /// of them whenever GameState.currentShipyard is set, and the postfix only uses them while
    /// LateenTrimState.HasValidAerodynamics is true.
    ///
    /// So in a shipyard a lateen added there, or one that was furled when the boat came in, has
    /// the flag false and reads with the game's own force. A lateen that was set when the boat
    /// came in keeps the flag true and the last figures from sea, and the postfix hands every
    /// pose and every bearing the same frozen force in the same world direction: the trim search
    /// finds nothing to choose between, and that sail pushes one way all round the ring.
    ///
    /// Clearing the flag for the length of one sail's evaluation sends that sail down the same
    /// path as the others. The lateens then read the game's own force, consistently, which is
    /// short of what Breathing Lateens makes at sea (see Known Issues). The flag is put back as it
    /// was, so the mod's own state is untouched once the evaluation ends.
    ///
    /// Everything is looked up by name, so there is no reference to the mod and nothing happens
    /// when it is absent. If it is installed and the lookup fails, that is logged once and the
    /// reading goes on without this.
    /// </summary>
    public static class BreathingLateens
    {
        private const string TrimTypeName = "BetterLateens.LateenTrimState";
        private const string FlagName = "HasValidAerodynamics";

        private static bool _looked;
        private static Type _trimType;
        private static MethodInfo _getFlag;
        private static MethodInfo _setFlag;
        private static bool _toldSuspended;

        /// <summary>
        /// Clears the mod's flag on this sail if it is set, and returns the component to hand back
        /// to Resume. Null when there is nothing to undo: no mod, not a lateen, or the flag was
        /// already false. Never throws.
        /// </summary>
        public static Component Suspend(Sail sail)
        {
            try
            {
                if (sail == null || sail.category != SailCategory.lateen) return null;
                if (!Resolve()) return null;

                Component trim = sail.GetComponent(_trimType);
                if (trim == null) return null;

                object flag = _getFlag.Invoke(trim, null);
                if (!(flag is bool) || !(bool)flag) return null;

                if (!_toldSuspended)
                {
                    _toldSuspended = true;
                    Plugin.Log.LogInfo($"[Compat] '{sail.sailName}' came into the shipyard set, carrying "
                        + "Breathing Lateens' force from sea. It is read with the game's own force, like every "
                        + "other lateen in a shipyard.");
                }

                // Last, so nothing after it can throw and leave the flag cleared with no one to put it back.
                _setFlag.Invoke(trim, new object[] { false });
                return trim;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning("[Compat] could not clear Breathing Lateens' force from sea on "
                    + $"'{sail?.sailName}': {(e.InnerException ?? e).Message}");
                return null;
            }
        }

        /// <summary>Puts back a flag Suspend cleared. Safe to call with null.</summary>
        public static void Resume(Component trim)
        {
            if (trim == null || _setFlag == null) return;
            try
            {
                _setFlag.Invoke(trim, new object[] { true });
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning("[Compat] could not restore Breathing Lateens' trim state: "
                    + (e.InnerException ?? e).Message);
            }
        }

        private static bool Resolve()
        {
            if (_looked) return _setFlag != null;

            // Asked at the first evaluation, by which time the chainloader has loaded every plugin.
            _looked = true;
            if (!ModDetect.IsLoaded(ModDetect.BreathingLateensGuid)) return false;

            _trimType = AccessTools.TypeByName(TrimTypeName);
            PropertyInfo prop = _trimType != null ? AccessTools.Property(_trimType, FlagName) : null;
            _getFlag = prop?.GetGetMethod(true);
            _setFlag = prop?.GetSetMethod(true);

            if (_trimType == null || _getFlag == null || _setFlag == null
                || prop.PropertyType != typeof(bool))
            {
                _setFlag = null;
                Plugin.Log.LogWarning("[Compat] Breathing Lateens is installed but "
                    + $"{TrimTypeName}.{FlagName} did not resolve, so a lateen that was set when the boat "
                    + "came into the shipyard may read with the force it last had at sea.");
                return false;
            }

            return true;
        }
    }
}
