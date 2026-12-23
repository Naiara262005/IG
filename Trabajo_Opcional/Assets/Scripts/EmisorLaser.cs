using System.Collections.Generic;
using UnityEngine;

// Dispara un láser continuo cian y calcula reflexiones reales sobre espejos ópticos hasta el receptor.
[RequireComponent(typeof(LineRenderer))]
public class EmisorLaser : MonoBehaviour
{
    public Transform puntoOrigen;
    public int maxRebotes = 6;
    public float distanciaMax = 22f;
    public LayerMask capasRayo = ~0;
    public ParticleSystem chispasImpacto;

    LineRenderer linea;
    readonly List<Vector3> puntos = new List<Vector3>(8);

    void Awake()
    {
        linea = GetComponent<LineRenderer>();
        linea.useWorldSpace = true;
    }

    void Update()
    {
        if (linea == null) return;

        Transform origenT = puntoOrigen != null ? puntoOrigen : transform;
        Vector3 origen = origenT.position;
        Vector3 dir = origenT.forward;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector3.left;
        dir.Normalize();

        puntos.Clear();
        puntos.Add(origen);

        EspejoOptico ultimoEspejo = null;
        Vector3 ultimoImpacto = origen;
        bool huboImpacto = false;

        for (int i = 0; i <= maxRebotes; i++)
        {
            if (!Physics.Raycast(origen, dir, out RaycastHit hit, distanciaMax, capasRayo, QueryTriggerInteraction.Ignore))
            {
                puntos.Add(origen + dir * distanciaMax);
                break;
            }

            EspejoOptico espejo = hit.collider.GetComponentInParent<EspejoOptico>();
            if (espejo != null && espejo == ultimoEspejo)
            {
                origen = hit.point + dir * 0.05f;
                continue;
            }

            Vector3 puntoHit = hit.point;
            ultimoImpacto = puntoHit;
            huboImpacto = true;

            ReceptorLaser receptor = hit.collider.GetComponentInParent<ReceptorLaser>();
            if (receptor != null)
            {
                puntos.Add(puntoHit);
                receptor.RegistrarImpacto(Time.deltaTime);
                break;
            }

            if (espejo != null && !espejo.danado)
            {
                Vector3 normal = espejo.transform.forward;
                normal.y = 0f;
                normal.Normalize();

                // Centrar el punto de rebote en el eje del pedestal para evitar deriva lateral.
                Vector3 centroEspejo = new Vector3(espejo.transform.position.x, puntoOrigen != null ? puntoOrigen.position.y : hit.point.y, espejo.transform.position.z);
                puntos.Add(centroEspejo);

                if (Vector3.Dot(dir, normal) < -0.1f)
                {
                    dir = Vector3.Reflect(dir, normal);
                    dir.y = 0f;
                    dir.Normalize();
                    origen = centroEspejo;
                    ultimoEspejo = espejo;
                    continue;
                }
                break;
            }

            puntos.Add(puntoHit);
            break;
        }

        linea.positionCount = puntos.Count;
        for (int i = 0; i < puntos.Count; i++)
            linea.SetPosition(i, puntos[i]);

        if (chispasImpacto != null)
        {
            if (huboImpacto)
            {
                chispasImpacto.transform.position = ultimoImpacto;
                if (!chispasImpacto.isPlaying) chispasImpacto.Play();
            }
            else if (chispasImpacto.isPlaying)
            {
                chispasImpacto.Stop();
            }
        }
    }
}
