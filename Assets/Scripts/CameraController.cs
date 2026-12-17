using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Cinemachine;
using Unity.Behavior;
using UnityEngine.AI;

public class CameraController : MonoBehaviour
{
    public List<CinemachineVirtualCameraBase> cameras;

    public int currentCameraIndex = 0;

    private readonly List<Behaviour> pausedNpcControllers = new List<Behaviour>();
    private readonly List<bool> npcControllerEnabledStates = new List<bool>();
    private readonly List<NavMeshAgent> pausedNavMeshAgents = new List<NavMeshAgent>();
    private readonly List<bool> navMeshStoppedStates = new List<bool>();
    private readonly List<Animator> pausedNpcAnimators = new List<Animator>();
    private readonly List<float> animatorSpeedStates = new List<float>();
    private readonly HashSet<Animator> trackedNpcAnimators = new HashSet<Animator>();

    //define player controller to use
    // public MainPlayerController playerController;


    //define game manager to use



    //camera intro duration
    [SerializeField] private float worldPanDuration = 15f;
    [SerializeField] private float playerZoomDuration = 8f;
    [SerializeField] private float targetZoomDuration = 10f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // UNCOMMENT IF EVER USE MULTIPLE CAMERAS BY CLICKING ONE KEY AGAIN

        //UnityEngine.Debug.Log("Camera Count: " + cameras.Count);

        //foreach (var camera in cameras)
        //{
        //    camera.gameObject.SetActive(false);
        //}
        //if (cameras.Count > 0)
        //{
        //    cameras[currentCameraIndex % cameras.Count].gameObject.SetActive(true);
        //}


        //calls coroutine for camera animations
        StartCoroutine(playCamerasStart());


    }

    //coroutine to switch between camera animations
    private IEnumerator playCamerasStart()
    {
        PauseNpcs();

        //disables player controller so user doesnt move while the animation goes
        //commented since it makes the player try to move in place while animation is playing lol
        // playerController.enabled = false;

        //Disable all cameras
        foreach(var camera in cameras)
        {
            camera.gameObject.SetActive(false);
        }

        //World Pan active 
        cameras[0].gameObject.SetActive(true);
        yield return new WaitForSeconds(worldPanDuration);
        cameras[0].gameObject.SetActive(false); //de-activate world pan camera

        //Player zoom active 
        cameras[1].gameObject.SetActive(true);
        yield return new WaitForSeconds(playerZoomDuration);
        cameras[1].gameObject.SetActive(false); //de-activate player zoom camera

        //Target zoom active
        cameras[2].gameObject.SetActive(true);
        yield return new WaitForSeconds(targetZoomDuration);
        cameras[2].gameObject.SetActive(false); //de-activate target zoon camera


        //Gameplay camera active (will be the only one staying active after)
        cameras[3].gameObject.SetActive(true);

        ResumeNpcs();

        //playerController.enabled = true; //controller comes back to work

        GameManager gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            gameManager.StartTimer();
        }
    }

    private void PauseNpcs()
    {
        foreach (SteeringAgent agent in FindObjectsByType<SteeringAgent>())
        {
            PauseNpcController(agent);
        }

        foreach (BehaviorGraphAgent agent in FindObjectsByType<BehaviorGraphAgent>())
        {
            PauseNpcController(agent);
        }

        foreach (NavMeshAgent agent in FindObjectsByType<NavMeshAgent>())
        {
            if (agent.CompareTag("Player"))
            {
                continue;
            }

            pausedNavMeshAgents.Add(agent);
            navMeshStoppedStates.Add(agent.isStopped);
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
            }

            PauseNpcAnimator(agent.GetComponentInChildren<Animator>());
        }
    }

    private void PauseNpcController(Behaviour controller)
    {
        if (controller.CompareTag("Player"))
        {
            return;
        }

        pausedNpcControllers.Add(controller);
        npcControllerEnabledStates.Add(controller.enabled);
        controller.enabled = false;

        PauseNpcAnimator(controller.GetComponentInChildren<Animator>());
    }

    private void PauseNpcAnimator(Animator animator)
    {
        if (animator == null || !trackedNpcAnimators.Add(animator))
        {
            return;
        }

        pausedNpcAnimators.Add(animator);
        animatorSpeedStates.Add(animator.speed);
        animator.speed = 0f;
    }

    private void ResumeNpcs()
    {
        for (int i = 0; i < pausedNavMeshAgents.Count; i++)
        {
            NavMeshAgent agent = pausedNavMeshAgents[i];
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = navMeshStoppedStates[i];
            }
        }

        for (int i = 0; i < pausedNpcAnimators.Count; i++)
        {
            if (pausedNpcAnimators[i] != null)
            {
                pausedNpcAnimators[i].speed = animatorSpeedStates[i];
            }
        }

        for (int i = 0; i < pausedNpcControllers.Count; i++)
        {
            if (pausedNpcControllers[i] != null)
            {
                pausedNpcControllers[i].enabled = npcControllerEnabledStates[i];
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        // UNCOMMENT IF EVER USE MULTIPLE CAMERAS BY CLICKING ONE KEY AGAIN

        //if(Keyboard.current.cKey.wasPressedThisFrame && cameras.Count > 0)
        //{
        //    UnityEngine.Debug.Log("C Pressed!");

        //    cameras[currentCameraIndex % cameras.Count].gameObject.SetActive(false);

        //    currentCameraIndex++;

        //    UnityEngine.Debug.Log(currentCameraIndex);

        //    cameras[currentCameraIndex % cameras.Count].gameObject.SetActive(true);
        //}




    }
}
