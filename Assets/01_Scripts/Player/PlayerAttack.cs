using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Camera aimCamera;
    [SerializeField] private float attackRange;
    [SerializeField] private LayerMask mineralLayerMask;

    // °£´Ü ÀÌÆåÆ®
    [SerializeField] private LineRenderer attackLine;
    [SerializeField] private float attackEffectDuration = 0.1f;
    private float attackEffectEndTime;

    private void Update()
    {
        if (attackLine != null && attackLine.enabled && Time.time >= attackEffectEndTime)
            attackLine.enabled = false;

        if (!Input.GetMouseButtonDown(0) || aimCamera == null)
            return;

        Vector3 mouseScreenPosition = Input.mousePosition;
        mouseScreenPosition.z = aimCamera.WorldToScreenPoint(transform.position).z;

        Vector2 mouseWorldPosition = aimCamera.ScreenToWorldPoint(mouseScreenPosition);
        Vector2 attackDirection = mouseWorldPosition - (Vector2)transform.position;

        TryAttack(attackDirection);
    }

    private void TryAttack(Vector2 direction)
    {
        if (direction.sqrMagnitude == 0f)
            return;

        Vector2 origin = transform.position;
        direction.Normalize();

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, attackRange, mineralLayerMask);

        Vector2 endPoint = hit.collider != null ? hit.point : origin + direction * attackRange;

        ShowAttackEffect(origin, endPoint);

        if (hit.collider != null && hit.collider.TryGetComponent<Mineral>(out var mineral))
            mineral.TakeHit();
    }

    private void ShowAttackEffect(Vector2 origin, Vector2 endPoint)
    {
        if (attackLine == null)
            return;

        float z = transform.position.z;

        attackLine.SetPosition(0, new Vector3(origin.x, origin.y, z));
        attackLine.SetPosition(1, new Vector3(endPoint.x, endPoint.y, z));
        attackLine.enabled = true;

        attackEffectEndTime = Time.time + attackEffectDuration;
    }
}
