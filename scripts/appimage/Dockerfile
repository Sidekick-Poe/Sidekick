FROM ubuntu:22.04

ENV DEBIAN_FRONTEND=noninteractive

RUN apt-get update \
    && apt-get install --yes --no-install-recommends \
        adwaita-icon-theme \
        ca-certificates \
        curl \
        desktop-file-utils \
        file \
        glib-networking \
        gobject-introspection \
        gsettings-desktop-schemas \
        libgdk-pixbuf-2.0-dev \
        libgirepository1.0-dev \
        libgtk-3-dev \
        libinput10 \
        libwebkit2gtk-4.1-0 \
        libwebkit2gtk-4.1-dev \
        librsvg2-dev \
        imagemagick \
        patchelf \
        perl \
        pkg-config \
        libxt6 \
        xsel \
        xz-utils \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /work