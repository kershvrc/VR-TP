using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class VRTP : UdonSharpBehaviour
{
    [Header("Teleport Target")]
    public Transform teleport;

    [Header("VR Settings")]
    public bool vrOnly = false;
    public bool hideInteractOnDesktop = true;

    private void Start()
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;
        if (Utilities.IsValid(localPlayer) && vrOnly && hideInteractOnDesktop && !localPlayer.IsUserInVR())
        {
            DisableInteractive = true;
        }
    }

    public override void Interact()
    {
        VRCPlayerApi localPlayer = Networking.LocalPlayer;
        if (!Utilities.IsValid(localPlayer) || teleport == null)
        {
            return;
        }

        if (vrOnly && !localPlayer.IsUserInVR())
        {
            return;
        }

        localPlayer.TeleportTo(teleport.position, teleport.rotation);
    }
}