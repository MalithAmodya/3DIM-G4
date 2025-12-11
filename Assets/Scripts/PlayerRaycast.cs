using UnityEngine;

public class PlayerRaycast : MonoBehaviour
    {
        public GameObject crosshair;
        public float interactionDistance;

        public LayerMask layers;

        void update()
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, interactionDistance))
            {
                if (hit.collider.gameObject.GetComponent<door>())
                {
                    crosshair.SetActive(true);
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        hit.collider.gameObject.GetComponent<door>().openClose();
                    }
                }
                else
                {
                    crosshair.SetActive(false);
                }

            }
            else
            {
                crosshair.SetActive(false);
            }
        }

    }