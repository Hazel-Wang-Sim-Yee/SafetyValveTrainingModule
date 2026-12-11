using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;
using UnityEngine.Events;

public class DisassemblyModule : MonoBehaviour
{
    private int stepCount = 1;
    private float multiStepDecimel = 0;
    public UnityEvent MultiStep1Completed;
    public UnityEvent MultiStep2Completed;
    public AudioSource CompletedSFX;
    public List<AudioSource> TasksTTS;

    public void StartModule()
    {
        GameObject arrow;
        TasksTTS[stepCount - 1].Play();
        arrow = GameObject.Find("arrow_" + stepCount);
    }

    public void StepCompleted(int step)
    {
        if (step == stepCount)
        {
            MenuController.instance.NextPage();

            if (step == 10)
            {
                MultiStep1Completed.Invoke();
            }
            if (step == 17)
            {
                MultiStep2Completed.Invoke();
            }
            stepCount++;
            StartCoroutine(CompletedAudio());
        }
    }

    public void MultiStep(float completionDemical)
    {
        multiStepDecimel += completionDemical;
    }

    public void MultiStepCompletionCheck(int step)
    {
        if (multiStepDecimel == 1)
        {
            StepCompleted(step);
            multiStepDecimel = 0;
        }
    }

    IEnumerator CompletedAudio()
    {
        int currentStep = stepCount;

        CompletedSFX.Play();

        yield return new WaitForSeconds(1);

        if (stepCount == currentStep)
        {
            TasksTTS[stepCount - 1].Play();
        }
    }
}
