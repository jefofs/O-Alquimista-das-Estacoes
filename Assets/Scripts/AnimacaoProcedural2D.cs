using UnityEngine;

public enum ModoAnimacaoProcedural
{
    Personagem,
    Vegetacao
}

public class AnimacaoProcedural2D : MonoBehaviour
{
    [SerializeField] private ModoAnimacaoProcedural _modo = ModoAnimacaoProcedural.Personagem;
    [SerializeField] private float _intensidade = 0.08f;
    [SerializeField] private float _velocidadeAnimacao = 9f;

    private Vector3 _escalaBase;
    private Quaternion _rotacaoBase;
    private Rigidbody2D _rb;
    private float _faseAleatoria;

    private void Awake()
    {
        _escalaBase = transform.localScale;
        _rotacaoBase = transform.localRotation;
        _rb = GetComponent<Rigidbody2D>();
        _faseAleatoria = Random.Range(0f, Mathf.PI * 2f);
    }

    private void LateUpdate()
    {
        if (Time.timeScale <= 0f) return;

        if (_modo == ModoAnimacaoProcedural.Personagem)
        {
            AnimarPersonagem();
        }
        else
        {
            AnimarVegetacao();
        }
    }

    private void AnimarPersonagem()
    {
        bool andando = _rb != null && _rb.linearVelocity.sqrMagnitude > 0.04f;

        if (andando)
        {
            float onda = Mathf.Sin((Time.time * _velocidadeAnimacao) + _faseAleatoria);
            float stretchY = 1f + (onda * _intensidade);
            float squashX = 1f - (onda * _intensidade * 0.75f);
            transform.localScale = new Vector3(_escalaBase.x * squashX, _escalaBase.y * stretchY, _escalaBase.z);

            float tilt = Mathf.Cos((Time.time * _velocidadeAnimacao) + _faseAleatoria) * 4.5f;
            transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
        }
        else
        {
            float respiracao = Mathf.Sin((Time.time * 2.6f) + _faseAleatoria) * (_intensidade * 0.35f);
            transform.localScale = new Vector3(
                _escalaBase.x * (1f - respiracao * 0.4f),
                _escalaBase.y * (1f + respiracao),
                _escalaBase.z
            );
            transform.localRotation = Quaternion.Lerp(transform.localRotation, _rotacaoBase, Time.deltaTime * 10f);
        }
    }

    private void AnimarVegetacao()
    {
        float vento = Mathf.Sin((Time.time * _velocidadeAnimacao) + _faseAleatoria);
        float angulo = vento * (_intensidade * 32f);
        float pulso = 1f + (vento * _intensidade * 0.25f);

        transform.localRotation = _rotacaoBase * Quaternion.Euler(0f, 0f, angulo);
        transform.localScale = new Vector3(_escalaBase.x, _escalaBase.y * pulso, _escalaBase.z);
    }
}
