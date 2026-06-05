using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PortalConfig", menuName = "Portal/PortalConfig")]
public class PortalConfig : ScriptableObject
{
    public List<PortalData> portals = new List<PortalData>();
}

[Serializable]
public class PortalData
{
    public string portalID;
    public string targetScene;
    public string targetPortalID;

    public Transform portalTransform;
}