using UnityEngine;
using UnityEngine.UI;

public class Unlock : MonoBehaviour
{
    [Header("Pieces")]
    public Transform fixedPiece;
    public Transform rotatingPiece;


    [Header("Settings")]
    public float minAngle = -120f;
    public float maxAngle = 120f;
    public float tolerance = 4f;

    [Header("UI")]
    
    public GameObject validation;

    private float currentAngle;
    private float targetAngle;
    public bool IsAligned { get; private set; }

    private bool unlocked = false;

    void Awake()
    {
        float randFixed = Random.Range(minAngle, maxAngle + 1f);
        

        fixedPiece.localRotation = Quaternion.Euler(0f, 0f, randFixed);
        SetAngle(0);
    }

    void Start()
    {
        const int maxAttempts = 100;
        int attempts = 0;
        float candidateAngle;

        do
        {
            candidateAngle = Random.Range(minAngle, maxAngle + 1f);
            attempts++;
            
            if (attempts > maxAttempts)
            {
                candidateAngle = currentAngle + (currentAngle >= 0 ? -maxAngle : maxAngle);
                break;
            }
        } while (Mathf.Abs(Mathf.DeltaAngle(candidateAngle, currentAngle)) <= tolerance);

        targetAngle = candidateAngle;
        fixedPiece.localRotation = Quaternion.Euler(0f, 0f, targetAngle);

        validation.SetActive(false);
       
        
        UpdateVisuals();
    }

    public void SetAngle(float normalizedValue)
    {
        normalizedValue = Mathf.Clamp01(normalizedValue);

        currentAngle = Mathf.Lerp(maxAngle, minAngle, normalizedValue);
        
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        rotatingPiece.localRotation = Quaternion.Euler(0f, 0f, currentAngle);

        float diff = Mathf.Abs(Mathf.DeltaAngle(currentAngle, targetAngle));
        IsAligned = diff <= tolerance;

    }

    public void CheckSolution()
    {
        if (IsAligned)
        {
            validation.SetActive(true);
            unlocked = true;
        }
    }

    public bool isUnlocked()
    {
        return unlocked;
    }

    float GetZRotation(Transform t)
    {
        float z = t.localEulerAngles.z;
        if (z > 180f) z -= 360f;
        return z;
    }
}