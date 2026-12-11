using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Keys (change in Inspector)")]
    public KeyCode grabKey = KeyCode.G;      // �� ����� (����� '�' ��� ���� �������� = G)
    public KeyCode releaseKey = KeyCode.A;   // �� ������� (����� '�' = A)

    [Header("Hand / Controller transform")]
    public Transform handTransform; // ���� ��� Transform ���� (controller) �� ��� Inspector

    [Header("Behaviour")]
    public bool attachToHand = true;
    public Vector3 attachOffset = Vector3.zero;
    public bool disableRigidbodyWhileHeld = true;

    // Internal
    private Rigidbody heldRb;
    private Transform heldObject;
    private bool isHolding = false;

    void Update()
    {
        if (Input.GetKeyDown(grabKey))
        {
            if (!isHolding)
            {
                TryGrabClosest();
            }
        }

        if (Input.GetKeyDown(releaseKey))
        {
            if (isHolding)
            {
                Release();
            }
        }
    }

    void TryGrabClosest()
    {
        // ���� ����: ���� �� ���� rigidbody ���� ��� ���
        float radius = 0.5f;
        Collider[] hits = Physics.OverlapSphere(handTransform.position, radius);
        float minDist = Mathf.Infinity;
        Rigidbody bestRb = null;
        Transform bestT = null;

        foreach (var c in hits)
        {
            Rigidbody rb = c.attachedRigidbody;
            if (rb == null) continue;

            float d = Vector3.Distance(handTransform.position, rb.transform.position);
            if (d < minDist)
            {
                minDist = d;
                bestRb = rb;
                bestT = rb.transform;
            }
        }

        if (bestRb != null)
        {
            Grab(bestT, bestRb);
        }
    }

    void Grab(Transform objTransform, Rigidbody rb)
    {
        heldObject = objTransform;
        heldRb = rb;
        isHolding = true;

        if (disableRigidbodyWhileHeld && heldRb != null)
        {
            heldRb.isKinematic = true;
        }

        if (attachToHand && handTransform != null)
        {
            heldObject.SetParent(handTransform);
            heldObject.localPosition = attachOffset;
            heldObject.localRotation = Quaternion.identity;
        }
    }

    void Release()
    {
        if (heldObject == null) return;

        if (attachToHand)
        {
            heldObject.SetParent(null);
        }

        if (disableRigidbodyWhileHeld && heldRb != null)
        {
            heldRb.isKinematic = false;
            // ����� ����� ���� �� ���� ��� hand �� ����:
            Rigidbody handRb = handTransform.GetComponent<Rigidbody>();
            if (handRb != null)
            {
                heldRb.linearVelocity = handRb.linearVelocity;
                heldRb.angularVelocity = handRb.angularVelocity;
            }
        }

        heldObject = null;
        heldRb = null;
        isHolding = false;
    }

    // �������� ��������: ���� ����� ����� �� ������
    void OnDrawGizmosSelected()
    {
        if (handTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(handTransform.position, 0.5f);
        }
    }
}