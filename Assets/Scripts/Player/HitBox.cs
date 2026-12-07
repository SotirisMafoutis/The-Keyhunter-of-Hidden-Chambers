using UnityEngine;

public class HitBox : MonoBehaviour
{
    public enum BodyPart { Head, Body, Legs }
    public BodyPart bodyPart;

    public float GetMultiplier()
    {
        switch (bodyPart)
        {
            case BodyPart.Head: return 2f;   // x2 damage
            case BodyPart.Body: return 1f;   // normal
            case BodyPart.Legs: return 0.75f; // -25%
            default: return 1f;
        }
    }
}