using UnityEngine;

namespace AllIn1VfxToolkit.Demo.Scripts
{
    public class AllIn1AutoRotate : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 30f;
        [SerializeField] private Vector3 rotationAxis = Vector3.up;
        [SerializeField] private bool ignorTimeScale = false;
        private void Update()
        {
            if (ignorTimeScale)
            {
                transform.Rotate(rotationAxis * (rotationSpeed * 0.017f), Space.Self);
            }
            else {
                transform.Rotate(rotationAxis * (rotationSpeed * Time.deltaTime), Space.Self);
            }
            
        }
    }
}