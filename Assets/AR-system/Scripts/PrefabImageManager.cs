using System;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.XR;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARAnchorManager))]
[RequireComponent(typeof(ARRaycastManager))]
[RequireComponent(typeof(ARPlaneManager))]
[RequireComponent(typeof(InputManager))]

public class PrefabImageManager : MonoBehaviour
{
    private GameObject diorama;

    [SerializeField]
    private GameObject placementIndicator;

    static List<ARRaycastHit> s_Hits = new List<ARRaycastHit>();
    List<ARAnchor> m_Anchors = new List<ARAnchor>();
    ARRaycastManager m_RaycastManager;
    ARAnchorManager m_AnchorManager;
    ARPlaneManager m_PlaneManager;
    bool placementIsValid;
    private Pose placementPose;
    InputManager inputManager;

    private bool setupDone = false;

    [SerializeField]
    Boolean scaleParticleSystems = false;
    [SerializeField]
    Boolean scaleAudio = false;
    [SerializeField]
    Boolean scaleLights = false;
    [SerializeField]
    float audioScale = 0.1f;
    [SerializeField]
    float lightScale = 0.1f;
    [SerializeField]
    ParticleSystemScalingMode particleSystemScalingMode = ParticleSystemScalingMode.Hierarchy;

    [SerializeField]
    private GameObject infoText;

    public void SetupScene()
    {
        if (!setupDone && s_Hits.Count > 0)
        {
            setupDone = true;
            // Instantiate the game object at hitPose position and rotation
            GameObject go = GameObject.FindGameObjectWithTag("DioramaOrigin");
            if (go == null)
            {
                infoText.GetComponent<TMPro.TextMeshProUGUI>().SetText("Set Up Scene: Can't find origin game object");
                return;
            }

            go.transform.SetPositionAndRotation(placementIndicator.transform.position + new Vector3(0f, 0.5f, 0f), placementIndicator.transform.rotation);
            placementIndicator.SetActive(false);
            m_PlaneManager.enabled = false;

            // Raycast hits are sorted by distance, so the first one will be the closest hit.
            Pose hitPose = s_Hits[0].pose;

            TrackableId hitTrackableId = s_Hits[0].trackableId;
            ARPlane hitPlane = m_PlaneManager.GetPlane(hitTrackableId);
            ARAnchor anchor = m_AnchorManager.AttachAnchor(hitPlane, hitPose);

            // check if ARAnchor could be created
            if (anchor == null)
                infoText.GetComponent<TMPro.TextMeshProUGUI>().SetText("Set Up Scene: Error creating anchor");
            else
            {
                m_Anchors.Add(anchor);

                go.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);

                // Set anchor as parent
                go.transform.parent = anchor.transform;

                //Disable placement indicator and stop plane finding
                //placementIndicator.SetActive(false);
                m_PlaneManager.enabled = false;
                diorama.SetActive(true);
                diorama.transform.SetPositionAndRotation(go.transform.position, go.transform.rotation);
                diorama.transform.SetParent(go.transform);
                infoText.GetComponent<TMPro.TextMeshProUGUI>().SetText("Nu kan du utforska dioramat!");
            }
        }
    }

    private void Start() {

    }

    private void Update()
    {
        if (setupDone)
        {
            return;
        }

        UpdatePlaceMentPose();
        UpdatePlacementIndicator();
    }

    private void Awake()
    {
        diorama = GameObject.FindGameObjectWithTag("Diorama");
        diorama.SetActive(false);
        m_RaycastManager = GetComponent<ARRaycastManager>();
        m_AnchorManager = GetComponent<ARAnchorManager>();
        m_PlaneManager = GetComponent<ARPlaneManager>();
        inputManager = GetComponent<InputManager>();
        infoText = GameObject.FindGameObjectWithTag("InfoText");
    }

    private void OnEnable()
    {
        inputManager.OnStartTouch += SetupScene;
    }

    private void OnDisable()
    {
        inputManager.OnEndTouch -= SetupScene;
    }


    private void UpdatePlacementIndicator()
    {
        if (placementIsValid)
        {
            placementIndicator.SetActive(true);

            Vector3 eulerRotation = Camera.main.transform.eulerAngles;

            placementIndicator.transform.SetPositionAndRotation(placementPose.position, Quaternion.Euler(placementPose.rotation.x, eulerRotation.y, placementPose.rotation.z));
        }
        else
        {
            placementIndicator.SetActive(false);
        }
    }

    private void UpdatePlaceMentPose()
    {
        var screenCenter = Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));
        m_RaycastManager.Raycast(screenCenter, s_Hits, TrackableType.PlaneWithinPolygon);

        placementIsValid = s_Hits.Count > 0;
        if (placementIsValid)
        {
            placementPose = s_Hits[0].pose;
        }
    }

    private void ScaleLightsAndAudio(GameObject objectToScale )
    {
        if(scaleParticleSystems)
        {
            ParticleSystem[] systems = objectToScale.GetComponentsInChildren<ParticleSystem>();
            if(systems != null && systems.Length > 0)
            {
                for(int p = 0; p < systems.Length; p++)
                {
                    ParticleSystem.MainModule m = systems[p].main;//.scalingMode = particleSystemScalingMode;
                    m.scalingMode = particleSystemScalingMode;
                }
            }
        }

        if(scaleAudio)
        {
            AudioSource[] audioSources = objectToScale.GetComponentsInChildren<AudioSource>();
            for(int a = 0; a < audioSources.Length; a++)
            {
                audioSources[a].minDistance = audioSources[a].minDistance * audioScale;
                audioSources[a].maxDistance = audioSources[a].maxDistance * audioScale;
            }
        }

        if(scaleLights)
        {
            Light[] lights = objectToScale.GetComponentsInChildren<Light>();
            for(int l = 0; l < lights.Length; l++)
            {
                lights[l].range =  (float)lights[l].range * (float)lightScale;
            }
        }
    }
}