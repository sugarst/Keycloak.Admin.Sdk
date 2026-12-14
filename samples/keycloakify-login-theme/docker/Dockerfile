ARG KC_BASE_IMAGE=quay.io/keycloak/keycloak:26.8.1
FROM ${KC_BASE_IMAGE} AS builder
ENV KC_HEALTH_ENABLED=true \
    KC_METRICS_ENABLED=true

COPY --chown=keycloak:keycloak --chmod=644 \
    dist_keycloak/portal-login-1.0.0-kc26.8.1.jar \
    /opt/keycloak/providers/

RUN touch -m --date=@1743465600 /opt/keycloak/providers/portal-login-*.jar \
    && /opt/keycloak/bin/kc.sh build

FROM ${KC_BASE_IMAGE}
COPY --from=builder /opt/keycloak/ /opt/keycloak/
ENTRYPOINT ["/opt/keycloak/bin/kc.sh"]
